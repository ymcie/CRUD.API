using Microsoft.Data.SqlClient;

namespace CRUD.API.IntegrationTests.Infrastructure;

public class TestDatabaseInitializer
{
    private readonly string databaseName;

    public TestDatabaseInitializer()
    {
        databaseName = $"CrudApiTests_{Guid.NewGuid():N}";
    }

    public string ConnectionString => $"Server=(localdb)\\MSSQLLocalDB;Integrated Security=true;Initial Catalog={databaseName};TrustServerCertificate=true;";

    public async Task InitializeAsync()
    {
        await CreateDatabaseAsync();
        await ExecuteScriptsAsync();
    }

    public async Task DisposeAsync()
    {
        string masterConnectionString = "Server=(localdb)\\MSSQLLocalDB;Integrated Security=true;Initial Catalog=master;TrustServerCertificate=true;";

        await using SqlConnection connection = new(masterConnectionString);
        await connection.OpenAsync();

        string sql = $"""
                      IF DB_ID('{databaseName}') IS NOT NULL
                      BEGIN
                          ALTER DATABASE [{databaseName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                          DROP DATABASE [{databaseName}];
                      END
                      """;

        await using SqlCommand command = new(sql, connection);
        await command.ExecuteNonQueryAsync();
    }

    private async Task CreateDatabaseAsync()
    {
        string masterConnectionString = "Server=(localdb)\\MSSQLLocalDB;Integrated Security=true;Initial Catalog=master;TrustServerCertificate=true;";

        await using SqlConnection connection = new(masterConnectionString);
        await connection.OpenAsync();

        string sql = $"CREATE DATABASE [{databaseName}]";

        await using SqlCommand command = new(sql, connection);
        await command.ExecuteNonQueryAsync();
    }

    private async Task ExecuteScriptsAsync()
    {
        string scriptsPath = Path.Combine(AppContext.BaseDirectory, "Scripts");
        string[] scriptFiles = Directory.GetFiles(scriptsPath, "*.sql", SearchOption.TopDirectoryOnly)
            .OrderBy(file => file, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        await using SqlConnection connection = new(ConnectionString);
        await connection.OpenAsync();

        foreach (string scriptFile in scriptFiles)
        {
            string script = await File.ReadAllTextAsync(scriptFile);
            await using SqlCommand command = new(script, connection);
            await command.ExecuteNonQueryAsync();
        }
    }
}
