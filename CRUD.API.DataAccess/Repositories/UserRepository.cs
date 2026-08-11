using CRUD.API.DataAccess.Abstractions;
using CRUD.API.DataAccess.Data;
using CRUD.API.DataAccess.Exceptions;
using CRUD.API.DataAccess.Models;
using Dapper;
using Microsoft.Data.SqlClient;

namespace CRUD.API.DataAccess.Repositories;

public partial class UserRepository : IUserRepository
{
    private readonly ISqlConnectionFactory sqlConnectionFactory;

    public UserRepository(ISqlConnectionFactory sqlConnectionFactory)
    {
        this.sqlConnectionFactory = sqlConnectionFactory;
    }

    public async Task<UserEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        using var connection = sqlConnectionFactory.CreateConnection();

        CommandDefinition command = new(
            "dbo.spUsers_GetById",
            new { Id = id },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        UserDataModel? user = await connection.QuerySingleOrDefaultAsync<UserDataModel>(command);

        if (user is null)
        {
            return null;
        }

        return new UserEntity
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Dob = DateOnly.FromDateTime(user.Dob)
        };
    }

    public async Task CreateAsync(UserEntity user, CancellationToken cancellationToken)
    {
        using var connection = sqlConnectionFactory.CreateConnection();

        CommandDefinition command = new(
            "dbo.spUsers_Create",
            new
            {
                user.Id,
                user.FirstName,
                user.LastName,
                user.Email,
                Dob = user.Dob.ToDateTime(TimeOnly.MinValue)
            },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        try
        {
            await connection.ExecuteAsync(command);
        }
        catch (SqlException exception) when (IsDuplicateEmailViolation(exception))
        {
            throw new DuplicateEmailException(user.Email, exception);
        }
    }

    public async Task<bool> UpdateAsync(UserEntity user, CancellationToken cancellationToken)
    {
        using var connection = sqlConnectionFactory.CreateConnection();

        CommandDefinition command = new(
            "dbo.spUsers_Update",
            new
            {
                user.Id,
                user.FirstName,
                user.LastName,
                user.Email,
                Dob = user.Dob.ToDateTime(TimeOnly.MinValue)
            },
            commandType: System.Data.CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        int rowsAffected = await connection.QuerySingleAsync<int>(command);
        return rowsAffected > 0;
    }

    private static bool IsDuplicateEmailViolation(SqlException exception)
    {
        foreach (SqlError error in exception.Errors)
        {
            if (error.Message.Contains("UQ_Users_Email", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return exception.Message.Contains("UQ_Users_Email", StringComparison.OrdinalIgnoreCase);
    }
}
