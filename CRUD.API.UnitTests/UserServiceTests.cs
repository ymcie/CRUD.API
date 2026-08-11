using CRUD.API.Application.Models;
using CRUD.API.Application.Services;
using CRUD.API.DataAccess.Abstractions;
using CRUD.API.DataAccess.Exceptions;
using CRUD.API.DataAccess.Models;

namespace CRUD.API.UnitTests;

public class UserServiceTests
{
    [Fact]
    public async Task CreateAsync_GeneratesNewId_AndPassesExpectedFieldsToRepository()
    {
        CreateUserRequest request = new()
        {
            FirstName = "Jane",
            LastName = "Doe",
            Email = "jane.doe@test.com",
            Dob = new DateOnly(1993, 5, 2)
        };

        FakeUserRepository repository = new();
        UserService service = new(repository);

        UserResponse response = await service.CreateAsync(request, CancellationToken.None);

        Assert.Equal(1, repository.CreateCallCount);
        Assert.NotNull(repository.CreatedUser);

        UserEntity createdUser = repository.CreatedUser!;

        Assert.NotEqual(Guid.Empty, createdUser.Id);
        Assert.Equal(createdUser.Id, response.Id);
        Assert.Equal(request.FirstName, createdUser.FirstName);
        Assert.Equal(request.LastName, createdUser.LastName);
        Assert.Equal(request.Email, createdUser.Email);
        Assert.Equal(request.Dob, createdUser.Dob);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task UpdateAsync_PassesCorrectIdAndRequestToRepository_AndReturnsRepositoryResult(bool repositoryResult)
    {
        Guid id = Guid.NewGuid();
        UpdateUserRequest request = new()
        {
            FirstName = "John",
            LastName = "Smith",
            Email = "john.smith@test.com",
            Dob = new DateOnly(1990, 1, 10)
        };

        FakeUserRepository repository = new()
        {
            UpdateResult = repositoryResult
        };

        UserService service = new(repository);

        bool result = await service.UpdateAsync(id, request, CancellationToken.None);

        Assert.Equal(repositoryResult, result);
        Assert.Equal(1, repository.UpdateCallCount);
        Assert.NotNull(repository.UpdatedUser);

        UserEntity updatedUser = repository.UpdatedUser!;

        Assert.Equal(id, updatedUser.Id);
        Assert.Equal(request.FirstName, updatedUser.FirstName);
        Assert.Equal(request.LastName, updatedUser.LastName);
        Assert.Equal(request.Email, updatedUser.Email);
        Assert.Equal(request.Dob, updatedUser.Dob);
    }

    [Fact]
    public async Task CreateAsync_ThrowsDuplicateEmailException_WhenRepositoryRejectsDuplicateEmail()
    {
        CreateUserRequest request = new()
        {
            FirstName = "Jane",
            LastName = "Doe",
            Email = "jane.doe@test.com",
            Dob = new DateOnly(1993, 5, 2)
        };

        FakeUserRepository repository = new()
        {
            CreateException = new DuplicateEmailException(request.Email)
        };

        UserService service = new(repository);

        await Assert.ThrowsAsync<DuplicateEmailException>(() => service.CreateAsync(request, CancellationToken.None));
    }

    private sealed class FakeUserRepository : IUserRepository
    {
        public UserEntity? CreatedUser { get; private set; }

        public UserEntity? UpdatedUser { get; private set; }

        public int CreateCallCount { get; private set; }

        public int UpdateCallCount { get; private set; }

        public bool UpdateResult { get; set; }

        public Exception? CreateException { get; set; }

        public Task<UserEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return Task.FromResult<UserEntity?>(null);
        }

        public Task CreateAsync(UserEntity user, CancellationToken cancellationToken)
        {
            if (CreateException is not null)
            {
                throw CreateException;
            }

            CreateCallCount++;
            CreatedUser = user;
            return Task.CompletedTask;
        }

        public Task<bool> UpdateAsync(UserEntity user, CancellationToken cancellationToken)
        {
            UpdateCallCount++;
            UpdatedUser = user;
            return Task.FromResult(UpdateResult);
        }
    }
}
