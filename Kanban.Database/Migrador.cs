using FluentMigrator.Runner;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Kanban.Database;

public static class Migrador
{
    private const int Tentativas = 30;
    private static readonly TimeSpan Espera = TimeSpan.FromSeconds(2);

    public static void Aplicar(string conexao)
    {
        AguardarBanco(conexao);

        using var provedor = new ServiceCollection()
            .AddFluentMigratorCore()
            .ConfigureRunner(r => r
                .AddPostgres()
                .WithGlobalConnectionString(conexao)
                .ScanIn(typeof(Migrador).Assembly).For.Migrations())
            .AddLogging(l => l.AddFluentMigratorConsole())
            .BuildServiceProvider();

        using var escopo = provedor.CreateScope();
        escopo.ServiceProvider.GetRequiredService<IMigrationRunner>().MigrateUp();
    }

    // O Postgres pode levar alguns segundos para aceitar conexões (ex.: container recém-iniciado).
    // Só tenta de novo em falhas transitórias; senha errada ou banco inexistente falham na hora.
    private static void AguardarBanco(string conexao)
    {
        for (var tentativa = 1; ; tentativa++)
        {
            try
            {
                using var teste = new NpgsqlConnection(conexao);
                teste.Open();
                return;
            }
            catch (Exception ex) when (tentativa < Tentativas && EhFalhaTransitoria(ex))
            {
                Console.WriteLine($"Banco indisponível ({tentativa}/{Tentativas}): {ex.Message}");
                Thread.Sleep(Espera);
            }
        }
    }

    private static bool EhFalhaTransitoria(Exception ex) => ex switch
    {
        PostgresException pg => pg.SqlState == PostgresErrorCodes.CannotConnectNow,
        NpgsqlException => true,
        TimeoutException => true,
        _ => false
    };
}
