using MinimalApi.Domain.Entities;

namespace MinimalApi.UnitTests.Tests;

public class AdministratorTests
{
    [Fact]
    public void GetSetProperties()
    {
        // Arrange && Act
        var administrator = new Administrator
        {
            Id = 1,
            Email = "test@test.com",
            Password = "test",
            Profile = "Adm"
        };

        // Assert
        Assert.Equal(1, administrator.Id);
        Assert.Equal("test@test.com", administrator.Email);
        Assert.Equal("test", administrator.Password);
        Assert.Equal("Adm", administrator.Profile);
    }
}