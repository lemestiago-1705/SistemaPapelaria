# Sistema Gerenciador de Papelaria

Sistema desktop desenvolvido em **C# Windows Forms** integrado ao banco de dados **MySQL**, criado para gerenciar as operações completas de uma papelaria.

## Objetivo do Sistema
Automatizar e centralizar o controle de estoque, fluxo de vendas (PDV), cadastro de clientes, fornecedores, categorias, produtos e usuários, garantindo integridade dos dados com transações SQL e arquitetura em camadas (Model, DAO e View).

## Tecnologias Utilizadas
- **Linguagem:** C# (.NET / Windows Forms)
- **Banco de Dados:** MySQL / MySQL Workbench
- **Conector:** MySql.Data
- **Arquitetura:** Programação Orientada a Objetos (POO) com padrão DAO (Data Access Object)

## Integrantes do Grupo
-  TIAGO ANDRADE LEMES 		   RA: 924204177
 - CHRISTOFFER FELIPE DOS SANTOS - RA:924206137.
  - LETICIA DE ARAUJO SOUZA - 	   RA:921101402

## Modelo do Banco de Dados
O banco `papelaria_db` conta com **13 tabelas** normalizadas e **4 relacionamentos N:N** (`itens_venda`, `itens_pedido_compra`, `produto_promocao` e `produto_fornecedor`).
- Diagrama completo (MER e Modelo Físico): disponível no arquivo `Modelagem_Papelaria.pdf` na raiz deste repositório.

## Passo a Passo para Criação do Banco de Dados
1. Abra o **MySQL Workbench** e conecte-se ao seu servidor local.
2. Abra o arquivo `papelaria_db.sql` localizado na raiz deste repositório.
3. Execute todo o script (ícone de raio) para criar o banco `papelaria_db`, as tabelas, chaves estrangeiras e inserir a massa de teste.

## Passo a Passo para Instalação e Execução
1. Clone ou baixe este repositório em sua máquina.
2. Abra o arquivo da solução **`SistemaPapelaria.sln`** no **Visual Studio**.
3. Caso o seu servidor MySQL local utilize senha no usuário `root`, abra o arquivo `Connection/Conexao.cs` e informe a senha no parâmetro `Pwd=`.
4. Restaure os pacotes NuGet (`MySql.Data`), se necessário.
5. Pressione **F5** para compilar e executar a aplicação.
6. Utilize as credenciais padrão de teste para acessar o sistema:
   - **Login:** `admin`
   - **Senha:** `1234`

## Screenshots do Sistema
![Tela de Login](screenshots/login.png)
![Menu Principal](screenshots/menu.png)
![Produtos e Estoque](screenshots/produtos.png)
![Nova Venda](screenshots/vendas.png)
![Relatório de Vendas](screenshots/relatorio.png)
