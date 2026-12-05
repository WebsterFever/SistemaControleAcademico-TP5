# Sistema de Controle Acadêmico — TP5

Projeto acadêmico em C# / .NET 10, ASP.NET Core Razor Pages, EF Core e SQL Server.

## Arquitetura
Models, Context, Repository, Service, UI e Pages. Console e web compartilham os serviços.

## Executar
Instale o SDK .NET 10 e configure SQL Server conforme [Banco de dados](Docs/Banco-de-Dados-TP5.md).

```bash
dotnet restore
dotnet build
dotnet run -- --test
dotnet run
dotnet run -- --web
```

Os testes usam memória e não precisam de SQL Server. As interfaces usam a variável SCA_CONNECTION_STRING. Crie e aplique a migration inicial conforme a documentação antes de executar as interfaces.

## Regras
IDs positivos e únicos por entidade; nomes com mais de dois caracteres; exclusão lógica; matrícula sem duplicidade, máximo cinco alunos; abertura com pelo menos dois alunos, professor e disciplina ativos; exclusão de turma somente quando fechada.

[Modelagem e multiplicidades](Docs/Modelagem-TP5.md)
