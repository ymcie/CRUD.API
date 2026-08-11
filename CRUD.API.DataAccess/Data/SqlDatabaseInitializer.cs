using Microsoft.Data.SqlClient;
using Microsoft.Data.SqlClient;

namespace CRUD.API.DataAccess.Data;

public class SqlDatabaseInitializer : IDatabaseInitializer
{
    private readonly string connectionString;

    public SqlDatabaseInitializer(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        SqlConnectionStringBuilder connectionStringBuilder = new(connectionString);
        string databaseName = connectionStringBuilder.InitialCatalog;

        if (string.IsNullOrWhiteSpace(databaseName))
        {
            throw new InvalidOperationException("Connection string must define Initial Catalog.");
        }

        SqlConnectionStringBuilder masterConnectionStringBuilder = new(connectionString)
        {
            InitialCatalog = "master"
        };

        await EnsureDatabaseExistsAsync(masterConnectionStringBuilder.ConnectionString, databaseName, cancellationToken);
        await EnsureSchemaAsync(connectionString, cancellationToken);
    }

    private static async Task EnsureDatabaseExistsAsync(string masterConnectionString, string databaseName, CancellationToken cancellationToken)
    {
        await using SqlConnection connection = new(masterConnectionString);
        await connection.OpenAsync(cancellationToken);

        string commandText = $"""
                             IF DB_ID(N'{databaseName.Replace("'", "''")}') IS NULL
                             BEGIN
                                 CREATE DATABASE [{databaseName.Replace("]", "]]")}]
                             END
                             """;

        await using SqlCommand command = new(commandText, connection);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static async Task EnsureSchemaAsync(string targetConnectionString, CancellationToken cancellationToken)
    {
        await using SqlConnection connection = new(targetConnectionString);
        await connection.OpenAsync(cancellationToken);

        string createTable = """
                             IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
                             BEGIN
                                 CREATE TABLE [dbo].[Users]
                                 (
                                     [Id] UNIQUEIDENTIFIER NOT NULL,
                                     [FirstName] NVARCHAR(100) NOT NULL,
                                     [LastName] NVARCHAR(100) NOT NULL,
                                     [Email] NVARCHAR(256) NOT NULL,
                                     [Dob] DATE NOT NULL,
                                     CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED ([Id] ASC),
                                     CONSTRAINT [UQ_Users_Email] UNIQUE ([Email])
                                 )
                             END
                             """;

        await using SqlCommand tableCommand = new(createTable, connection);
        await tableCommand.ExecuteNonQueryAsync(cancellationToken);

        string createSpCreate = """
                                CREATE OR ALTER PROCEDURE [dbo].[spUsers_Create]
                                    @Id UNIQUEIDENTIFIER,
                                    @FirstName NVARCHAR(100),
                                    @LastName NVARCHAR(100),
                                    @Email NVARCHAR(256),
                                    @Dob DATE
                                AS
                                BEGIN
                                    SET NOCOUNT ON;

                                    INSERT INTO [dbo].[Users] ([Id], [FirstName], [LastName], [Email], [Dob])
                                    VALUES (@Id, @FirstName, @LastName, @Email, @Dob);
                                END;
                                """;

        await using SqlCommand spCreateCommand = new(createSpCreate, connection);
        await spCreateCommand.ExecuteNonQueryAsync(cancellationToken);

        string createSpUpdate = """
                                CREATE OR ALTER PROCEDURE [dbo].[spUsers_Update]
                                    @Id UNIQUEIDENTIFIER,
                                    @FirstName NVARCHAR(100),
                                    @LastName NVARCHAR(100),
                                    @Email NVARCHAR(256),
                                    @Dob DATE
                                AS
                                BEGIN
                                    SET NOCOUNT ON;

                                    UPDATE [dbo].[Users]
                                    SET [FirstName] = @FirstName,
                                        [LastName] = @LastName,
                                        [Email] = @Email,
                                        [Dob] = @Dob
                                    WHERE [Id] = @Id;

                                    SELECT @@ROWCOUNT;
                                END;
                                """;

        await using SqlCommand spUpdateCommand = new(createSpUpdate, connection);
        await spUpdateCommand.ExecuteNonQueryAsync(cancellationToken);

        string createSpGetById = """
                                 CREATE OR ALTER PROCEDURE [dbo].[spUsers_GetById]
                                     @Id UNIQUEIDENTIFIER
                                 AS
                                 BEGIN
                                     SET NOCOUNT ON;

                                     SELECT [Id], [FirstName], [LastName], [Email], [Dob]
                                     FROM [dbo].[Users]
                                     WHERE [Id] = @Id;
                                 END;
                                 """;

        await using SqlCommand spGetByIdCommand = new(createSpGetById, connection);
        await spGetByIdCommand.ExecuteNonQueryAsync(cancellationToken);
    }
}
