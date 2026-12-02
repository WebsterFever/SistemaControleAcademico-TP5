using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SistemaControleAcademico.Context;

public class DatabaseContextFactory : IDesignTimeDbContextFactory<DatabaseContext>
{
    public DatabaseContext CreateDbContext(string[] args)
    {
        var connection = Environment.GetEnvironmentVariable("SCA_CONNECTION_STRING");
        if (string.IsNullOrWhiteSpace(connection))
            throw new InvalidOperationException("Configure a variável SCA_CONNECTION_STRING.");
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseSqlServer(connection).Options;
        return new DatabaseContext(options);
    }
}
