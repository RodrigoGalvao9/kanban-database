using FluentMigrator;

namespace Kanban.Database.Migrations;

[Migration(1)]
public class M001_Inicial : ForwardOnlyMigration
{
    public override void Up()
    {
        // Banco que já foi criado pelo EF: só registra a versão
        if (Schema.Table("Quadros").Exists())
            return;

        Execute.Sql("""
            COLE AQUI O SQL DO 001_inicial.sql DA PRIMEIRA RESPOSTA
            """);
    }
}