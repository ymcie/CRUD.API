using System.Net;
using System.Net.Http.Json;
using CRUD.API.Application.Models;
using CRUD.API.IntegrationTests.Infrastructure;

namespace CRUD.API.IntegrationTests;

public class UsersEndpointsTests : IClassFixture<LocalDbWebApplicationFactory>
{
    private readonly HttpClient httpClient;

    public UsersEndpointsTests(LocalDbWebApplicationFactory localDbWebApplicationFactory)
    {
        httpClient = localDbWebApplicationFactory.CreateClient();
    }

    [Fact]
    public async Task CreateThenGet_ShouldReturnCreatedUser()
    {
        CreateUserRequest createRequest = new()
        {
            FirstName = "Jane",
            LastName = "Doe",
            Email = "jane.doe@example.com",
            Dob = new DateOnly(1990, 1, 1)
        };

        HttpResponseMessage createResponse = await httpClient.PostAsJsonAsync("/api/users", createRequest);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        UserResponse? createdUser = await createResponse.Content.ReadFromJsonAsync<UserResponse>();

        Assert.NotNull(createdUser);

        HttpResponseMessage getResponse = await httpClient.GetAsync($"/api/users/{createdUser!.Id}");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        UserResponse? fetchedUser = await getResponse.Content.ReadFromJsonAsync<UserResponse>();

        Assert.NotNull(fetchedUser);
        Assert.Equal(createdUser.Id, fetchedUser!.Id);
        Assert.Equal(createRequest.FirstName, fetchedUser.FirstName);
        Assert.Equal(createRequest.LastName, fetchedUser.LastName);
        Assert.Equal(createRequest.Email, fetchedUser.Email);
        Assert.Equal(createRequest.Dob, fetchedUser.Dob);
    }

    [Fact]
    public async Task Update_ShouldPersistChanges()
    {
        CreateUserRequest createRequest = new()
        {
            FirstName = "John",
            LastName = "Smith",
            Email = "john.smith@example.com",
            Dob = new DateOnly(1985, 4, 10)
        };

        HttpResponseMessage createResponse = await httpClient.PostAsJsonAsync("/api/users", createRequest);

        UserResponse? createdUser = await createResponse.Content.ReadFromJsonAsync<UserResponse>();

        Assert.NotNull(createdUser);

        UpdateUserRequest updateRequest = new()
        {
            FirstName = "Johnny",
            LastName = "Smith",
            Email = "johnny.smith@example.com",
            Dob = new DateOnly(1985, 4, 10)
        };

        HttpResponseMessage updateResponse = await httpClient.PutAsJsonAsync($"/api/users/{createdUser!.Id}", updateRequest);

        Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);

        HttpResponseMessage getResponse = await httpClient.GetAsync($"/api/users/{createdUser.Id}");

        UserResponse? updatedUser = await getResponse.Content.ReadFromJsonAsync<UserResponse>();

        Assert.NotNull(updatedUser);
        Assert.Equal(updateRequest.FirstName, updatedUser!.FirstName);
        Assert.Equal(updateRequest.Email, updatedUser.Email);
    }
}
