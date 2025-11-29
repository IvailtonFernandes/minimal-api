
using System.Net;
using System.Net.Http.Json;
using MinimalApi.Domain.DTOs;
using MinimalApi.Domain.Entities;
using MinimalApi.IntegrationTests.Infrastructure;

public class VehicleServiceTests(MinimalApiWebAppFactory factory) : BaseIntegrationTest(factory)
{
    [Fact]
    public async Task CreateVehicle_ShouldSucceed_WithValidParameters()
    {
        // Arrange
        var client = await CreateAuthenticatedClientAsync();
        var newVehicle = new VehicleDTO
        {
            Name = "TestCar",
            Brand = "TestBrand",
            Year = 2022
        };

        // Act
        var response = await client.PostAsJsonAsync("/vehicles", newVehicle);
        var createdVehicle = await response.Content.ReadFromJsonAsync<Vehicle>();

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(createdVehicle);
        Assert.Equal(newVehicle.Name, createdVehicle.Name);
        Assert.Equal(newVehicle.Brand, createdVehicle.Brand);
        Assert.Equal(newVehicle.Year, createdVehicle.Year);
    }

    [Fact]
    public async Task CreateVehicle_ShouldFail_WithInvalidParameters()
    {
        // Arrange
        var client = await CreateAuthenticatedClientAsync();
        var invalidVehicle = new VehicleDTO
        {
            Name = "",
            Brand = "",
            Year = 0
        };

        // Act
        var response = await client.PostAsJsonAsync("/vehicles", invalidVehicle);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetVehicles_ShouldReturnList_ForAuthorizedUser()
    {
        // Arrange
        var client = await CreateAuthenticatedClientAsync();

        // Act
        var response = await client.GetAsync("/vehicles");
        var vehicles = await response.Content.ReadFromJsonAsync<List<Vehicle>>();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(vehicles);
    }

    [Fact]
    public async Task GetVehicleById_ShouldReturnVehicle_ForValidId()
    {
        // Arrange
        var client = await CreateAuthenticatedClientAsync();
        var newVehicle = new VehicleDTO
        {
            Name = "FindCar",
            Brand = "FindBrand",
            Year = 2023
        };
        var createResponse = await client.PostAsJsonAsync("/vehicles", newVehicle);
        var createdVehicle = await createResponse.Content.ReadFromJsonAsync<Vehicle>();

        // Act
        var response = await client.GetAsync($"/vehicles/{createdVehicle.Id}");
        var vehicle = await response.Content.ReadFromJsonAsync<Vehicle>();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(vehicle);
        Assert.Equal(newVehicle.Name, vehicle.Name);
    }

    [Fact]
    public async Task GetVehicleById_ShouldReturnNotFound_ForInvalidId()
    {
        // Arrange
        var client = await CreateAuthenticatedClientAsync();

        // Act
        var response = await client.GetAsync("/vehicles/999999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UpdateVehicle_ShouldSucceed_WithValidParameters()
    {
        // Arrange
        var client = await CreateAuthenticatedClientAsync();
        var newVehicle = new VehicleDTO
        {
            Name = "UpdateCar",
            Brand = "UpdateBrand",
            Year = 2021
        };
        var createResponse = await client.PostAsJsonAsync("/vehicles", newVehicle);
        var createdVehicle = await createResponse.Content.ReadFromJsonAsync<Vehicle>();
        var updateDto = new VehicleDTO
        {
            Name = "UpdatedCar",
            Brand = "UpdatedBrand",
            Year = 2022
        };

        // Act
        var response = await client.PutAsJsonAsync($"/vehicles/{createdVehicle.Id}", updateDto);
        var updatedVehicle = await response.Content.ReadFromJsonAsync<Vehicle>();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(updatedVehicle);
        Assert.Equal(updateDto.Name, updatedVehicle.Name);
        Assert.Equal(updateDto.Brand, updatedVehicle.Brand);
        Assert.Equal(updateDto.Year, updatedVehicle.Year);
    }

    [Fact]
    public async Task UpdateVehicle_ShouldFail_WithInvalidParameters()
    {
        // Arrange
        var client = await CreateAuthenticatedClientAsync();
        var newVehicle = new VehicleDTO
        {
            Name = "FailUpdateCar",
            Brand = "FailUpdateBrand",
            Year = 2020
        };
        var createResponse = await client.PostAsJsonAsync("/vehicles", newVehicle);
        var createdVehicle = await createResponse.Content.ReadFromJsonAsync<Vehicle>();
        var invalidDto = new VehicleDTO
        {
            Name = "",
            Brand = "",
            Year = 0
        };

        // Act
        var response = await client.PutAsJsonAsync($"/vehicles/{createdVehicle.Id}", invalidDto);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task DeleteVehicle_ShouldSucceed_ForValidId()
    {
        // Arrange
        var client = await CreateAuthenticatedClientAsync();
        var newVehicle = new VehicleDTO
        {
            Name = "DeleteCar",
            Brand = "DeleteBrand",
            Year = 2019
        };
        var createResponse = await client.PostAsJsonAsync("/vehicles", newVehicle);
        var createdVehicle = await createResponse.Content.ReadFromJsonAsync<Vehicle>();

        // Act
        var response = await client.DeleteAsync($"/vehicles/{createdVehicle.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task DeleteVehicle_ShouldReturnNotFound_ForInvalidId()
    {
        // Arrange
        var client = await CreateAuthenticatedClientAsync();

        // Act
        var response = await client.DeleteAsync("/vehicles/999999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}