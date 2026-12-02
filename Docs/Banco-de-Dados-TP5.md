# Banco de dados TP5

Copie .env.example para .env e defina uma senha forte. Execute docker compose up -d.

No PowerShell, configure a conexão (substitua a senha pela mesma usada no Docker):

    $env:SCA_CONNECTION_STRING = "Server=localhost,1433;Database=SCA_TP5;User Id=sa;Password=SUA_SENHA;TrustServerCertificate=True"

Instale a ferramenta EF Core 10, caso ainda não esteja instalada:

    dotnet tool install --global dotnet-ef --version 10.0.0
    dotnet restore
    dotnet ef migrations add InitialCreate
    dotnet ef database update

A configuração prepara as quatro entidades e a tabela de matrículas. Os repositories do TP4 ainda usam memória e serão migrados na próxima etapa. As exclusões lógicas serão filtradas nas consultas de registros ativos, preservando o histórico.
