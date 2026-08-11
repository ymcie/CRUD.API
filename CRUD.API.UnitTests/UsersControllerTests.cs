using CRUD.API.Application.Abstractions;
using CRUD.API.Application.Models;
using CRUD.API.Controllers;
using CRUD.API.DataAccess.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace CRUD.API.UnitTests;

public class UsersControllerTests
{
    [Fact]
    public async Task GetById_Returns404_WhenServiceReturnsNull()
    {
        StubUserService userService = new()
        {
            GetByIdResponse = null
        };

        UsersController controller = new(userService);

        IActionResult result = await controller.GetById(Guid.NewGuid(), CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task GetById_Returns200WithPayload_WhenFound()
    {
        UserResponse expected = new()
        {
            Id = Guid.NewGuid(),
            FirstName = "Jane",
            LastName = "Doe",
            Email = "jane.doe@test.com",
            Dob = new DateOnly(1992, 3, 4)
        };

        StubUserService userService = new()
        {
            GetByIdResponse = expected
        };

        UsersController controller = new(userService);

        IActionResult result = await controller.GetById(expected.Id, CancellationToken.None);

        OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);
        UserResponse payload = Assert.IsType<UserResponse>(okResult.Value);

        Assert.Equal(expected.Id, payload.Id);
        Assert.Equal(expected.FirstName, payload.FirstName);
        Assert.Equal(expected.LastName, payload.LastName);
        Assert.Equal(expected.Email, payload.Email);
        Assert.Equal(expected.Dob, payload.Dob);
    }

    [Fact]
    public async Task Create_Returns201Created_WithCreatedAtAction()
    {
        CreateUserRequest request = new()
        {
            FirstName = "Chris",
            LastName = "Brown",
            Email = "chris.brown@test.com",
            Dob = new DateOnly(1995, 9, 15)
        };

        UserResponse created = new()
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            Dob = request.Dob
        };

        StubUserService userService = new()
        {
            CreateResponse = created
        };

        UsersController controller = new(userService);

        IActionResult result = await controller.Create(request, CancellationToken.None);

        CreatedAtActionResult createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(UsersController.GetById), createdResult.ActionName);

        Assert.NotNull(createdResult.RouteValues);
        Assert.True(createdResult.RouteValues!.ContainsKey("id"));
        Assert.Equal(created.Id, createdResult.RouteValues["id"]);

        UserResponse payload = Assert.IsType<UserResponse>(createdResult.Value);
        Assert.Equal(created.Id, payload.Id);
        Assert.Equal(created.FirstName, payload.FirstName);
        Assert.Equal(created.LastName, payload.LastName);
        Assert.Equal(created.Email, payload.Email);
        Assert.Equal(created.Dob, payload.Dob);
    }

    [Fact]
    public async Task Create_Returns409Conflict_WhenEmailAlreadyExists()
    {
        CreateUserRequest request = new()
        {
            FirstName = "Jane",
            LastName = "Doe",
            Email = "jane.doe@test.com",
            Dob = new DateOnly(1990, 1, 1)
        };

        StubUserService userService = new()
        {
            CreateException = new DuplicateEmailException(request.Email)
        };

        UsersController controller = new(userService);

        IActionResult result = await controller.Create(request, CancellationToken.None);

        ConflictObjectResult conflictResult = Assert.IsType<ConflictObjectResult>(result);
        Assert.NotNull(conflictResult.Value);
    }

    private sealed class StubUserService : IUserService
    {
        public UserResponse? GetByIdResponse { get; set; }

        public UserResponse CreateResponse { get; set; } = new();

        public Exception? CreateException { get; set; }

        public bool UpdateResponse { get; set; }

        public Task<UserResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return Task.FromResult(GetByIdResponse);
        }

        public Task<UserResponse> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken)
        {
            if (CreateException is not null)
            {
                throw CreateException;
            }

            return Task.FromResult(CreateResponse);
        }

        public Task<bool> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken cancellationToken)
        {
            return Task.FromResult(UpdateResponse);
        }
    }
}
