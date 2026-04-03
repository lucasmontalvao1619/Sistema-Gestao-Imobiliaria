using System.Globalization;
using System.Text;

namespace LucasOliveira_LaboratorioProgramacao;

public class Imovel
{
    public int ID { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string Bairro { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public double AreaConstruida { get; set; }
    public double ValorVenda { get; set; }
    public string Status { get; set; } = string.Empty;
}

internal static class Program
{
    private const string ArquivoImoveis = "imoveis.txt";
    private const string ArquivoParametros = "parametros.txt";
    private const string StatusEmEstoque = "Em Estoque";
    private const string StatusVendido = "Vendido";

    private static readonly List<Imovel> Imoveis = new();
    private static readonly double[] PercentuaisComissao = new double[4];

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        CarregarDadosIniciais();

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Sistema de Gestão Imobiliária ===");
            Console.WriteLine("1 - Cadastrar Parâmetros de Comissão");
            Console.WriteLine("2 - Cadastrar Imóvel");
            Console.WriteLine("3 - Listar Imóveis e Estimativa de Comissão");
            Console.WriteLine("4 - Atualizar Status de Venda");
            Console.WriteLine("5 - Sair");
            Console.Write("Escolha uma opção: ");

            try
            {
                var entrada = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(entrada))
                {
                    Console.WriteLine("Opção inválida.");
                    continue;
                }

                var opcao = int.Parse(entrada.Trim(), CultureInfo.InvariantCulture);

                switch (opcao)
                {
                    case 1:
                        CadastrarParametrosComissao();
                        break;
                    case 2:
                        CadastrarImovel();
                        break;
                    case 3:
                        ListarImoveisComComissao();
                        break;
                    case 4:
                        AtualizarStatusVenda();
                        break;
                    case 5:
                        SalvarTodosArquivos();
                        Console.WriteLine("Código encerrado");
                        return;
                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Use apenas números no menu.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Número fora do intervalo permitido.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        }
    }

    private static void CarregarDadosIniciais()
    {
        CarregarParametrosArquivo();
        CarregarImoveisArquivo();
    }

    private static void CarregarParametrosArquivo()
    {
        try
        {
            if (!File.Exists(ArquivoParametros))
            {
                for (var i = 0; i < 4; i++)
                    PercentuaisComissao[i] = 0;
                SalvarParametrosArquivo();
                return;
            }

            var linhas = File.ReadAllLines(ArquivoParametros, Encoding.UTF8);
            for (var i = 0; i < 4; i++)
            {
                if (i < linhas.Length && double.TryParse(linhas[i].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var p))
                    PercentuaisComissao[i] = p;
                else
                    PercentuaisComissao[i] = 0;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Não foi possível carregar {ArquivoParametros}: {ex.Message}. Numere os percentuais.");
            for (var i = 0; i < 4; i++)
                PercentuaisComissao[i] = 0;
        }
    }

    private static void SalvarParametrosArquivo()
    {
        try
        {
            var sb = new StringBuilder();
            for (var i = 0; i < 4; i++)
            {
                sb.AppendLine(PercentuaisComissao[i].ToString(CultureInfo.InvariantCulture));
            }
            File.WriteAllText(ArquivoParametros, sb.ToString(), Encoding.UTF8);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao salvar parâmetros: {ex.Message}");
        }
    }

    private static void CarregarImoveisArquivo()
    {
        try
        {
            Imoveis.Clear();
            if (!File.Exists(ArquivoImoveis))
            {
                File.WriteAllText(ArquivoImoveis, string.Empty, Encoding.UTF8);
                return;
            }

            foreach (var linha in File.ReadAllLines(ArquivoImoveis, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(linha))
                    continue;

                var partes = linha.Split('|');
                if (partes.Length < 8)
                    continue;

                if (!int.TryParse(partes[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var id))
                    continue;
                if (!double.TryParse(partes[5].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var area))
                    continue;
                if (!double.TryParse(partes[6].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var valor))
                    continue;

                Imoveis.Add(new Imovel
                {
                    ID = id,
                    Nome = UnescapePipe(partes[1]),
                    Descricao = UnescapePipe(partes[2]),
                    Bairro = UnescapePipe(partes[3]),
                    Cidade = UnescapePipe(partes[4]),
                    AreaConstruida = area,
                    ValorVenda = valor,
                    Status = UnescapePipe(partes[7])
                });
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao carregar imóveis: {ex.Message}");
        }
    }

    private static void SalvarImoveisArquivo()
    {
        try
        {
            var sb = new StringBuilder();
            foreach (var im in Imoveis)
            {
                sb.AppendLine(string.Join("|",
                    im.ID.ToString(CultureInfo.InvariantCulture),
                    EscapePipe(im.Nome),
                    EscapePipe(im.Descricao),
                    EscapePipe(im.Bairro),
                    EscapePipe(im.Cidade),
                    im.AreaConstruida.ToString(CultureInfo.InvariantCulture),
                    im.ValorVenda.ToString(CultureInfo.InvariantCulture),
                    EscapePipe(im.Status)));
            }
            File.WriteAllText(ArquivoImoveis, sb.ToString(), Encoding.UTF8);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao salvar imóveis: {ex.Message}");
        }
    }

    private static string EscapePipe(string s)
    {
        return s.Replace("|", "¦", StringComparison.Ordinal);
    }

    private static string UnescapePipe(string s)
    {
        return s.Replace("¦", "|", StringComparison.Ordinal);
    }

    private static void SalvarTodosArquivos()
    {
        SalvarImoveisArquivo();
        SalvarParametrosArquivo();
    }

    public static double CalcularComissao(double areaConstruida, double valorVenda)
    {
        var indice = ObterIndiceFaixaArea(areaConstruida);
        var pct = PercentuaisComissao[indice];
        return valorVenda * (pct / 100.0);
    }

    private static int ObterIndiceFaixaArea(double area)
    {
        if (area <= 50) return 0;
        if (area <= 300) return 1;
        if (area <= 2000) return 2;
        return 3;
    }

    private static void CadastrarParametrosComissao()
    {
        Console.WriteLine("Cadastro das 4 porcentagens de comissão (%) por faixa de área.");
        Console.WriteLine("Faixa 1: até 50 m² | Faixa 2: > 50 até 300 | Faixa 3: > 300 até 2000 | Faixa 4: > 2000 m²");

        for (var i = 0; i < 4; i++)
        {
            try
            {
                Console.Write($"Percentual faixa {i + 1} (%): ");
                var texto = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(texto))
                {
                    Console.WriteLine("Valor vazio.");
                    return;
                }

                if (!double.TryParse(texto.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var p))
                {
                    Console.WriteLine("Número inválido. Cadastro interrompido.");
                    return;
                }

                if (p < 0 || p > 100)
                {
                    Console.WriteLine("Percentual deve estar entre 0 e 100. Cadastro interrompido.");
                    return;
                }

                PercentuaisComissao[i] = p;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro na leitura: {ex.Message}");
                return;
            }
        }

        SalvarParametrosArquivo();
        Console.WriteLine("Parâmetros salvos em parametros.txt.");
    }

    private static void CadastrarImovel()
    {
        try
        {
            var proximoId = Imoveis.Count == 0 ? 1 : Imoveis.Max(i => i.ID) + 1;

            Console.Write("Nome: ");
            var nome = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(nome))
            {
                Console.WriteLine("Nome é obrigatório.");
                return;
            }

            Console.Write("Descrição: ");
            var descricao = Console.ReadLine() ?? string.Empty;

            Console.Write("Bairro: ");
            var bairro = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(bairro))
            {
                Console.WriteLine("Bairro é obrigatório.");
                return;
            }

            Console.Write("Cidade: ");
            var cidade = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(cidade))
            {
                Console.WriteLine("Cidade é obrigatória.");
                return;
            }

            Console.Write("Área construída (m²): ");
            var tArea = Console.ReadLine();
            if (!double.TryParse(tArea?.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var area) || area <= 0)
            {
                Console.WriteLine("Área inválida.");
                return;
            }

            Console.Write("Valor de venda: ");
            var tValor = Console.ReadLine();
            if (!double.TryParse(tValor?.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var valor) || valor < 0)
            {
                Console.WriteLine("Valor inválido.");
                return;
            }

            var imovel = new Imovel
            {
                ID = proximoId,
                Nome = nome.Trim(),
                Descricao = descricao.Trim(),
                Bairro = bairro.Trim(),
                Cidade = cidade.Trim(),
                AreaConstruida = area,
                ValorVenda = valor,
                Status = StatusEmEstoque
            };

            Imoveis.Add(imovel);
            SalvarImoveisArquivo();
            Console.WriteLine($"Imóvel cadastrado com ID {imovel.ID} e status '{StatusEmEstoque}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao cadastrar imóvel: {ex.Message}");
        }
    }

    private static void ListarImoveisComComissao()
    {
        if (Imoveis.Count == 0)
        {
            Console.WriteLine("Nenhum imóvel cadastrado.");
            return;
        }

        foreach (var im in Imoveis)
        {
            var comissao = CalcularComissao(im.AreaConstruida, im.ValorVenda);
            var faixa = ObterIndiceFaixaArea(im.AreaConstruida) + 1;
            Console.WriteLine("---");
            Console.WriteLine($"ID: {im.ID}");
            Console.WriteLine($"Nome: {im.Nome}");
            Console.WriteLine($"Descrição: {im.Descricao}");
            Console.WriteLine($"Bairro: {im.Bairro}");
            Console.WriteLine($"Cidade: {im.Cidade}");
            Console.WriteLine($"Área construída (m²): {im.AreaConstruida.ToString(CultureInfo.InvariantCulture)}");
            Console.WriteLine($"Valor de venda: {im.ValorVenda.ToString("N2", CultureInfo.InvariantCulture)}");
            var pctAplicado = PercentuaisComissao[faixa - 1].ToString(CultureInfo.InvariantCulture);
            Console.WriteLine($"Faixa de comissão aplicada: {faixa} (% aplicado: {pctAplicado}%)");
            Console.WriteLine($"Estimativa de comissão: {comissao.ToString("N2", CultureInfo.InvariantCulture)}");
            Console.WriteLine($"Status: {im.Status}");
        }
        Console.WriteLine("---");
    }

    private static void AtualizarStatusVenda()
    {
        try
        {
            Console.Write("ID do imóvel para marcar como vendido: ");
            var texto = Console.ReadLine();
            if (!int.TryParse(texto?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var id))
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            var imovel = Imoveis.FirstOrDefault(i => i.ID == id);
            if (imovel == null)
            {
                Console.WriteLine("Imóvel não encontrado.");
                return;
            }

            if (!string.Equals(imovel.Status, StatusEmEstoque, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"Somente imóveis com status '{StatusEmEstoque}' podem ser atualizados. Status atual: {imovel.Status}");
                return;
            }

            imovel.Status = StatusVendido;
            SalvarImoveisArquivo();
            Console.WriteLine($"Status atualizado para '{StatusVendido}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao atualizar status: {ex.Message}");
        }
    }
}
