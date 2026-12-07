using MySqlConnector;

namespace LocacaoMidias.Infrastructure;

/// <summary>
/// Em ambiente de desenvolvimento, resolve a conexão local com MariaDB/MySQL
/// (suportando XAMPP sem senha ou MariaDB com senha padrão "1234") e garante
/// que o schema <c>locacao_midias</c> esteja criado a partir de <c>banco/locacao_midias.sql</c>.
/// </summary>
public static class LocalDatabaseBootstrap
{
    private const string DefaultDatabase = "locacao_midias";

    public static string ResolveConnectionString(WebApplicationBuilder builder)
    {
        var configured = builder.Configuration.GetConnectionString("DefaultConnection");

        if (!builder.Environment.IsDevelopment())
        {
            if (string.IsNullOrWhiteSpace(configured))
            {
                throw new InvalidOperationException(
                    "Connection string 'DefaultConnection' não configurada. " +
                    "Em produção, defina a variável de ambiente ConnectionStrings__DefaultConnection.");
            }

            return configured;
        }

        var candidates = BuildDevelopmentCandidates(configured);
        Exception? lastError = null;

        foreach (var candidate in candidates)
        {
            try
            {
                var targetBuilder = new MySqlConnectionStringBuilder(candidate);
                var databaseName = string.IsNullOrWhiteSpace(targetBuilder.Database)
                    ? DefaultDatabase
                    : targetBuilder.Database;

                targetBuilder.Database = databaseName;

                var serverBuilder = new MySqlConnectionStringBuilder(targetBuilder.ConnectionString)
                {
                    Database = string.Empty,
                    ConnectionTimeout = 3
                };

                using var serverConn = new MySqlConnection(serverBuilder.ConnectionString);
                serverConn.Open();

                EnsureSchemaInitialized(serverConn, databaseName, builder.Environment.ContentRootPath);
                return targetBuilder.ConnectionString;
            }
            catch (MySqlException ex)
            {
                lastError = ex;
            }
        }

        throw new InvalidOperationException(
            "Não foi possível conectar ao MariaDB/MySQL local (porta 3306). " +
            "Certifique-se de que o serviço MariaDB/MySQL esteja em execução (ou inicie apenas o módulo MySQL no XAMPP). " +
            "Caso utilize outra senha ou porta, copie appsettings.Development.example.json para appsettings.Development.json e ajuste DefaultConnection. " +
            $"Detalhe técnico: {lastError?.Message}",
            lastError);
    }

    private static List<string> BuildDevelopmentCandidates(string? configured)
    {
        var candidates = new List<string>();

        if (!string.IsNullOrWhiteSpace(configured))
        {
            candidates.Add(configured);

            // Se o arquivo local manteve senha vazia (padrão XAMPP), permite fallback para "1234" (padrão do livro).
            var parsed = new MySqlConnectionStringBuilder(configured);
            if (string.IsNullOrEmpty(parsed.Password))
            {
                parsed.Password = "1234";
                candidates.Add(parsed.ConnectionString);
            }

            return candidates;
        }

        candidates.Add($"Server=localhost;Port=3306;Database={DefaultDatabase};User=root;Password=;");
        candidates.Add($"Server=localhost;Port=3306;Database={DefaultDatabase};User=root;Password=1234;");
        return candidates;
    }

    private static void EnsureSchemaInitialized(MySqlConnection serverConn, string databaseName, string contentRootPath)
    {
        using var checkCmd = serverConn.CreateCommand();
        checkCmd.CommandText =
            "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = @db AND TABLE_NAME = 'locacao';";
        checkCmd.Parameters.AddWithValue("@db", databaseName);

        var exists = Convert.ToInt64(checkCmd.ExecuteScalar()) > 0;
        if (exists)
        {
            return;
        }

        var scriptPath = Path.Combine(contentRootPath, "banco", "locacao_midias.sql");
        if (!File.Exists(scriptPath))
        {
            return;
        }

        var sql = File.ReadAllText(scriptPath);
        using var initCmd = serverConn.CreateCommand();
        initCmd.CommandText = sql;
        initCmd.ExecuteNonQuery();
    }
}
