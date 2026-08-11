using CRUD.API.DataAccess.Models;

namespace CRUD.API.DataAccess.Abstractions;

public interface IUserRepository
{
    Task<UserEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task CreateAsync(UserEntity user, CancellationToken cancellationToken);

    Task<bool> UpdateAsync(UserEntity user, CancellationToken cancellationToken);
}
