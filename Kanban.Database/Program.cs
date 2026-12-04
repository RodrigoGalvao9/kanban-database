using Kanban.Database;

var conexao = Environment.GetEnvironmentVariable("ConnectionStrings__Default");

if (string.IsNullOrWhiteSpace(conexao))
{
    Console.Error.WriteLine(
        "ERRO: defina a variável de ambiente ConnectionStrings__Default " +
        "(ex.: Host=localhost;Port=5432;Database=kanban;Username=kanban;Password=...).");
    return 1;
}

Migrador.Aplicar(conexao);
return 0;
