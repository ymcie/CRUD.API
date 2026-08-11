using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace CRUD.API.IntegrationTests.Infrastructure;

public class LocalDbWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly TestDatabaseInitializer testDatabaseInitializer;

    public LocalDbWebApplicationFactory()
    {
        testDatabaseInitializer = new TestDatabaseInitializer();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, configurationBuilder) =>
        {
            Dictionary<string, string?> configuration = new()
            {
                ["ConnectionStrings:DefaultConnection"] = testDatabaseInitializer.ConnectionString
            };

            configurationBuilder.AddInMemoryCollection(configuration);
        });
    }

    public async Task InitializeAsync()
    {
        await testDatabaseInitializer.InitializeAsync();
    }

    public new async Task DisposeAsync()
    {
        await testDatabaseInitializer.DisposeAsync();
    }
}
