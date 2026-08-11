using CRUD.API.Application.Abstractions;
using CRUD.API.Application.Services;
using CRUD.API.DataAccess.Abstractions;
using CRUD.API.DataAccess.Data;
using CRUD.API.DataAccess.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddSingleton<ISqlConnectionFactory>(_ =>
{
    string connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

    return new SqlConnectionFactory(connectionString);
});
builder.Services.AddSingleton<IDatabaseInitializer>(_ =>
{
    string connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

    return new SqlDatabaseInitializer(connectionString);
});
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

IDatabaseInitializer databaseInitializer = app.Services.GetRequiredService<IDatabaseInitializer>();
await databaseInitializer.InitializeAsync(CancellationToken.None);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program;
