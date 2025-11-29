using System.Net;
using System.Net.Http.Json;
using MinimalApi.Domain.DTOs;
using MinimalApi.Domain.Enums;
using MinimalApi.Domain.ModelViews;
using MinimalApi.Domain.ViewModels;
using MinimalApi.IntegrationTests.Infrastructure;

namespace MinimalApi.IntegrationTests.Tests;

public class AdministratorServiceTests(MinimalApiWebAppFactory factory) : BaseIntegrationTest(factory)
{
    [Fact]
    public async Task CreateAdministrator_ShouldSucceed_WithValidParameters()
    {
        // Arrange
        var client = await CreateAuthenticatedClientAsync();

        var newAdmin = new AdministratorDTO
        {
            Email = "test_email_adm@test.com",
            Password = "test_password",
            Profile = Profile.Adm
        };

        // Act
        var response = await client.PostAsJsonAsync("/administrators", newAdmin);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var createdAdmin = await response.Content.ReadFromJsonAsync<AdministratorViewModel>();
        Assert.NotNull(createdAdmin);
        Assert.Equal(newAdmin.Email, createdAdmin.Email);
        Assert.Equal(newAdmin.Profile.ToString(), createdAdmin.Profile);
    }

    [Fact]
    public async Task CreateAdministrator_ShouldFail_WithInvalidParameters()
    {
        // Arrange
        var client = await CreateAuthenticatedClientAsync();
        var invalidAdmin = new AdministratorDTO
        {
            Email = "", // Invalid email
            Password = "",
            Profile = Profile.Adm
        };
        // Act
        var response = await client.PostAsJsonAsync("/administrators", invalidAdmin);
        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }


    [Fact]
    public async Task GetAdministrators_ShouldReturnList_ForAuthorizedUser()
    {
        // Arrange: default login is Adm
        var client = await CreateAuthenticatedClientAsync();
        // Act
        var response = await client.GetAsync("/administrators");
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var admins = await response.Content.ReadFromJsonAsync<List<AdministratorViewModel>>();
        Assert.NotNull(admins);
    }

    [Fact]
    public async Task GetAdministrators_ShouldReturnUnauthorized_ForNonAdm()
    {
        // Arrange: create and login as Editor
        var unauthEmail = "editor_user@test.com";
        var unauthPassword = "editor_password";
        var client = await CreateAuthenticatedClientAsync();
        var newEditor = new AdministratorDTO
        {
            Email = unauthEmail,
            Password = unauthPassword,
            Profile = Profile.Editor
        };

        var postResponse = await client.PostAsJsonAsync("/administrators", newEditor);
        postResponse.EnsureSuccessStatusCode();

        // Login as Editor
        var unauthClient = CreateUnauthenticatedClient();
        var loginDto = new LoginDTO { Email = unauthEmail, Password = unauthPassword };
        var loginResponse = await unauthClient.PostAsJsonAsync("/administrators/login", loginDto);
        var loginContent = await loginResponse.Content.ReadFromJsonAsync<AdministratorLoginViewModel>();
        unauthClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", loginContent?.Token);

        // Act
        var response = await unauthClient.GetAsync("/administrators");

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task GetAdministratorById_ShouldReturnAdmin_ForValidId()
    {
        // Arrange: default login is Adm
        var client = await CreateAuthenticatedClientAsync();
        // First, create an admin
        var newAdmin = new AdministratorDTO
        {
            Email = "find_admin@test.com",
            Password = "test_password",
            Profile = Profile.Adm
        };
        var createResponse = await client.PostAsJsonAsync("/administrators", newAdmin);
        var createdAdmin = await createResponse.Content.ReadFromJsonAsync<AdministratorViewModel>();
        // Act
        var response = await client.GetAsync($"/administrators/{createdAdmin.Id}");
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var admin = await response.Content.ReadFromJsonAsync<AdministratorViewModel>();
        Assert.NotNull(admin);
        Assert.Equal(newAdmin.Email, admin.Email);
    }

    [Fact]
    public async Task GetAdministratorById_ShouldReturnNotFound_ForInvalidId()
    {
        // Arrange: default login is Adm
        var client = await CreateAuthenticatedClientAsync();
        // Act
        var response = await client.GetAsync("/administrators/999999");
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task LoginAdministrator_ShouldSucceed_WithValidCredentials()
    {
        // Arrange
        var client = await CreateAuthenticatedClientAsync();
        var newAdmin = new AdministratorDTO
        {
            Email = "login_admin@test.com",
            Password = "login_password",
            Profile = Profile.Adm
        };
        // Create admin
        await client.PostAsJsonAsync("/administrators", newAdmin);
        var loginDto = new LoginDTO
        {
            Email = newAdmin.Email,
            Password = newAdmin.Password
        };
        // Act
        var response = await client.PostAsJsonAsync("/administrators/login", loginDto);
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var loginResult = await response.Content.ReadFromJsonAsync<AdministratorViewModel>();
        Assert.NotNull(loginResult);
        Assert.Equal(newAdmin.Email, loginResult.Email);
    }

    [Fact]
    public async Task LoginAdministrator_ShouldFail_WithInvalidCredentials()
    {
        // Arrange
        var client = await CreateAuthenticatedClientAsync();
        var loginDto = new LoginDTO
        {
            Email = "notfound@test.com",
            Password = "wrongpassword"
        };
        // Act
        var response = await client.PostAsJsonAsync("/administrators/login", loginDto);
        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}