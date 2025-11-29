using System.Text.Json.Serialization;
using MinimalApi.Domain.Enums;

namespace MinimalApi.Domain.ViewModels;

public record AdministratorViewModel
{
    public int Id { get; set; }
    public string Email { get; set; } = default!;
    public string Profile { get; set; } = default!;
}