using FluentMigrator.Runner;
using Microsoft.Extensions.DependencyInjection;

namespace Kanban.Database;

public static class Migrador
{
    public static void Aplicar(string conexao)
    {
        using var provedor = new ServiceCollection()
            .AddFluentMigratorCore()
            .ConfigureRunner(r => r
                .AddSQLite()
                .WithGlobalConnectionString(conexao)
                .ScanIn(typeof(Migrador).Assembly).For.Migrations())
            .AddLogging(l => l.AddFluentMigratorConsole())
            .BuildServiceProvider();

        using var escopo = provedor.CreateScope();
        escopo.ServiceProvider.GetRequiredService<IMigrationRunner>().MigrateUp();
    }
}