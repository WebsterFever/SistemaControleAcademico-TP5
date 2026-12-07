# Sistema de Controle Acadêmico — TP5

Projeto acadêmico desenvolvido em C# com .NET 10, ASP.NET Core Razor Pages, Entity Framework Core e SQL Server.

## Requisitos

- Visual Studio 2026 ou SDK .NET 10.
- SQL Server LocalDB (Windows).
- Ferramenta dotnet-ef 10.

## Configuração e execução

Abra o arquivo `SistemaControleAcademico.csproj` no Visual Studio. Em View > Terminal, abra o PowerShell na pasta do projeto.

### 1. Restaurar e compilar

```powershell
dotnet restore
dotnet build
```

### 2. Configurar o banco de dados

```powershell
sqllocaldb info
sqllocaldb start MSSQLLocalDB
$env:SCA_CONNECTION_STRING = "Server=(localdb)\MSSQLLocalDB;Database=SCA_TP5;Trusted_Connection=True;TrustServerCertificate=True"
dotnet ef --version
```

Caso dotnet-ef não esteja instalado:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.0
```

Se a pasta Migrations ainda não existir, gere a migration inicial:

```powershell
dotnet ef migrations add InitialCreate
```

Crie ou atualize o banco:

```powershell
dotnet ef database update
```

A variável de conexão deve ser configurada novamente ao abrir outro terminal. O LocalDB utiliza a autenticação do Windows, sem senha adicional. Como alternativa, consulte [SQL Server com Docker](Docs/Banco-de-Dados-TP5.md).

### 3. Interface console

```powershell
dotnet run
```

Selecione as operações pelo menu numérico. Digite 0 para sair.

### 4. Interface web — Razor Pages

```powershell
dotnet run -- --web
```

Abra no navegador o endereço localhost informado no terminal. Use Ctrl+C para encerrar o servidor.

### 5. Testes automatizados

```powershell
dotnet run -- --test
```

Resultado observado na execução de 07/12/2026: **22/22 aprovados**. Os testes utilizam repositórios em memória e não dependem do SQL Server. A persistência deve ser verificada separadamente pelas interfaces.

## Arquitetura

| Camada | Responsabilidade |
|---|---|
| Models | Entidades Aluno, Professor, Disciplina e Turma |
| UI / Pages | Interface console e web, tratamento de erros |
| Service | Regras de negócio e validações |
| Repository | Operações de acesso aos dados |
| Context | Mapeamento e persistência com EF Core |
| Program.cs | Inicialização e injeção de dependências |
| Tests | Testes das operações pela UI compartilhada |

## Funcionalidades e regras de negócio

- Cadastro, consulta e exclusão lógica de alunos, professores e disciplinas.
- IDs positivos e únicos por entidade; nomes com mais de dois caracteres.
- Criação, consulta, abertura, fechamento e exclusão de turmas.
- Matrículas sem duplicidade, com limite de cinco alunos por turma.
- Abertura de turma com pelo menos dois alunos, professor e disciplina alocados e ativos.
- Registros excluídos permanecem disponíveis para consultas históricas, mas não participam de novas matrículas ou alocações.
- Exclusão de turma somente quando fechada.

## Documentação

- [Modelagem, multiplicidades e exclusão lógica](Docs/Modelagem-TP5.md)
- [Configuração alternativa do banco de dados](Docs/Banco-de-Dados-TP5.md)
