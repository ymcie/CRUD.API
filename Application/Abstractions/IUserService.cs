using CRUD.API.Application.Models;

namespace CRUD.API.Application.Abstractions;

public interface IUserService
{
    Task<UserResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<UserResponse> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken);

    Task<bool> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken cancellationToken);
}
