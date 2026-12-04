using Kanban.Database;

Migrador.Aplicar(Environment.GetEnvironmentVariable("ConnectionStrings__Default")
    ?? "Data Source=kanban.db");