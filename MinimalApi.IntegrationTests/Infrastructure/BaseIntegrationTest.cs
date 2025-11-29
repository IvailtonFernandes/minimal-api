using System.Net.Http.Headers;
using System.Net.Http.Json;
using MinimalApi.Domain.DTOs;
using MinimalApi.Domain.ModelViews;

namespace MinimalApi.IntegrationTests.Infrastructure;

public class BaseIntegrationTest : IClassFixture<MinimalApiWebAppFactory>
{
    private readonly MinimalApiWebAppFactory _factory;
    private HttpClient? _authorizedClient;
    public HttpClient CreateUnauthenticatedClient() => _factory.CreateClient();

    // NOTE: This Email and Password are defined in the API database seed
    private const string ApiSeedAdmEmail = "administrador@teste.com";
    private const string ApiSeedAdmPassword = "123456";

    public BaseIntegrationTest(MinimalApiWebAppFactory factory)
    {
        _factory = factory;
    }

    public async Task<HttpClient> CreateAuthenticatedClientAsync(
        string email = ApiSeedAdmEmail,
        string password = ApiSeedAdmPassword)
    {
        if (_authorizedClient is not null)
        {
            return _authorizedClient;
        }

        HttpClient client = CreateUnauthenticatedClient();

        var loginDTO = new LoginDTO
        {
            Email = email,
            Password = password
        };

        var loginResponse = await client.PostAsJsonAsync("/administrators/login", loginDTO);
        loginResponse.EnsureSuccessStatusCode();

        var loginContent = await loginResponse.Content.ReadFromJsonAsync<AdministratorLoginViewModel>();
        if (loginContent?.Token is null)
        {
            throw new InvalidOperationException("Login token is null.");
        }

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", loginContent.Token);
        _authorizedClient = client;

        return client;
    }
}