# Sistema de Gestão Imobiliária

## 📌 Descrição

Este projeto consiste em uma aplicação de console desenvolvida em C# (.NET), com o objetivo de simular um sistema simples de gestão imobiliária.

O sistema permite cadastrar imóveis, definir parâmetros de comissão e calcular automaticamente a estimativa de comissão com base na área construída de cada imóvel.

---

## ⚙️ Funcionalidades

* Cadastro de parâmetros de comissão por faixa de área
* Cadastro de imóveis
* Listagem de imóveis com cálculo de comissão
* Atualização do status de venda (Em Estoque → Vendido)
* Persistência de dados em arquivos `.txt`

---

## 🧠 Regras de Negócio

* A comissão é calculada com base na área do imóvel:

  * Até 50 m²
  * 51 a 300 m²
  * 301 a 2000 m²
  * Acima de 2000 m²

* Fórmula utilizada:

  Comissão = Valor do imóvel × Percentual da faixa

* Todo imóvel cadastrado inicia com status **"Em Estoque"**

---

## 💾 Arquivos Utilizados

* `imoveis.txt` → armazena os dados dos imóveis
* `parametros.txt` → armazena os percentuais de comissão

---

## ▶️ Como Executar

1. Abrir o projeto no Visual Studio
2. Compilar a solução
3. Executar o programa
4. Utilizar o menu exibido no console

---

## 📂 Estrutura do Projeto

* `Program.cs` → código principal
* `Imovel` → classe que representa o imóvel
* Arquivos `.txt` → armazenamento dos dados

---

## 🛠️ Tecnologias Utilizadas

* C#
* .NET
* Aplicação Console

---

## 📌 Observações

* O sistema utiliza tratamento de erros com `try-catch`
* Os dados são carregados automaticamente ao iniciar o programa
* É necessário cadastrar os parâmetros de comissão antes de calcular valores

---

## 👤 Autor

Lucas Oliveira
