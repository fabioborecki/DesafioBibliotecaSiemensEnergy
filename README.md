# Sistema de Gestão de Biblioteca

Plataforma full-stack para gerenciamento de acervo bibliográfico, desenvolvida com foco em manutenibilidade e padrões sênior de desenvolvimento.

## Tecnologias e Infraestrutura

* **Back-end:** .NET 9 (C#) com Entity Framework Core.
* **Front-end:** React, TypeScript e Context API.
* **Banco de Dados:** PostgreSQL via Docker.
* **Testes:** xUnit, Moq e FluentAssertions.
* **Editor:** Configurado para Visual Studio Code.

## Como Executar o Projeto

### 1. Infraestrutura (Docker)
O projeto utiliza Docker para gerenciar o banco de dados. Na raiz do projeto, inicie o container:

```bash
docker-compose up -d
```

### 2. Configuração do Banco (Migrations)
Com o banco ativo, aplique as migrations para criar as tabelas e popular os dados de teste (Seed):

```bash
cd Biblioteca.Api
dotnet ef database update
cd ..
```

### 3. Execução via Visual Studio Code (Recomendado)
O projeto está totalmente configurado para o VS Code. Para rodar o ambiente completo (Back + Front):

1.  Abra a pasta raiz no VS Code.
2.  Pressione **F5** ou acesse a aba **Executar e Depurar** e escolha a opção **"Full Stack"**.
3.  O VS Code executará a tarefa de build, iniciará a API (Swagger) e o servidor do React automaticamente.

### 4. Execução Manual (Terminal)
Caso prefira não utilizar o VS Code, você pode iniciar os serviços separadamente:
* **API:** `cd Biblioteca.Api && dotnet run`
* **Front-end:** `cd Biblioteca.Web && npm run dev`

## Testes de Unidade
Para garantir a integridade das regras de negócio (validações de serviços), execute:

```bash
dotnet test
```

