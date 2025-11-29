using MinimalApi.Infraetrutura.Db;
using MinimalApi.DTOs;
using Microsoft.EntityFrameworkCore; 
using MinimalApi.Extensions;

var builder = WebApplication.CreateBuilder(args);

#region Services
builder.Services.AddAuthenticationServices(builder.Configuration);
builder.Services.AddApplicationServices();
builder.Services.AddSwaggerServices();
builder.Services.AddDatabaseServices(builder.Configuration);
#endregion

var app = builder.Build();

#region Endpoints 
app.MapHomeEndpoint();
app.MapAdministratorEndpoints();
app.MapVehicleEndpoints();
#endregion

#region Middleware
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();
#endregion

app.Run();

public partial class Program { }