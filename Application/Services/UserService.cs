using CRUD.API.Application.Abstractions;
using CRUD.API.Application.Models;
using CRUD.API.DataAccess.Abstractions;
using CRUD.API.DataAccess.Models;

namespace CRUD.API.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository userRepository;

    public UserService(IUserRepository userRepository)
    {
        this.userRepository = userRepository;
    }

    public async Task<UserResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        UserEntity? user = await userRepository.GetByIdAsync(id, cancellationToken);

        if (user is null)
        {
            return null;
        }

        return MapToResponse(user);
    }

    public async Task<UserResponse> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken)
    {
        UserEntity user = new()
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            Dob = request.Dob
        };

        await userRepository.CreateAsync(user, cancellationToken);

        return MapToResponse(user);
    }

    public async Task<bool> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        UserEntity user = new()
        {
            Id = id,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            Dob = request.Dob
        };

        return await userRepository.UpdateAsync(user, cancellationToken);
    }

    private static UserResponse MapToResponse(UserEntity user)
    {
        return new UserResponse
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Dob = user.Dob
        };
    }
}
