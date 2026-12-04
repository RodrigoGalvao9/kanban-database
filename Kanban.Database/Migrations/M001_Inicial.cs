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
            CREATE TABLE "Quadros" (
                "Id" INTEGER NOT NULL CONSTRAINT "PK_Quadros" PRIMARY KEY AUTOINCREMENT,
                "Nome" TEXT NOT NULL,
                "Cor" INTEGER NOT NULL
            );
            CREATE TABLE "Colunas" (
                "Id" INTEGER NOT NULL CONSTRAINT "PK_Colunas" PRIMARY KEY AUTOINCREMENT,
                "QuadroId" INTEGER NOT NULL,
                "Nome" TEXT NOT NULL,
                "Cor" INTEGER NOT NULL,
                "Posicao" INTEGER NOT NULL,
                CONSTRAINT "FK_Colunas_Quadros_QuadroId" FOREIGN KEY ("QuadroId") REFERENCES "Quadros" ("Id") ON DELETE CASCADE
            );
            CREATE TABLE "Cartoes" (
                "Id" INTEGER NOT NULL CONSTRAINT "PK_Cartoes" PRIMARY KEY AUTOINCREMENT,
                "ColunaId" INTEGER NOT NULL,
                "Nome" TEXT NOT NULL,
                "Cor" INTEGER NOT NULL,
                "Posicao" INTEGER NOT NULL,
                "Descricao" TEXT NULL,
                CONSTRAINT "FK_Cartoes_Colunas_ColunaId" FOREIGN KEY ("ColunaId") REFERENCES "Colunas" ("Id") ON DELETE CASCADE
            );
            CREATE UNIQUE INDEX "IX_Quadros_Nome" ON "Quadros" ("Nome");
            CREATE UNIQUE INDEX "IX_Colunas_QuadroId_Nome" ON "Colunas" ("QuadroId", "Nome");
            CREATE INDEX "IX_Colunas_QuadroId_Posicao" ON "Colunas" ("QuadroId", "Posicao");
            CREATE UNIQUE INDEX "IX_Cartoes_ColunaId_Nome" ON "Cartoes" ("ColunaId", "Nome");
            CREATE INDEX "IX_Cartoes_ColunaId_Posicao" ON "Cartoes" ("ColunaId", "Posicao");
            """);
    }
}