using MinimalApi.Domain.Entities;

namespace MinimalApi.UnitTests.Tests;

public class VehicleTests
{
    [Fact]
    public void GetSetProperties()
    {
        // Arrange && Act
        var vehicle = new Vehicle
        {
            Id = 1,
            Name = "test name",
            Brand = "test brand",
            Year = 2000
        };

        // Assert
        Assert.Equal(1, vehicle.Id);
        Assert.Equal("test name", vehicle.Name);
        Assert.Equal("test brand", vehicle.Brand);
        Assert.Equal(2000, vehicle.Year);
    }
}