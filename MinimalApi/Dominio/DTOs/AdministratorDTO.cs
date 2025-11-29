
using MinimalApi.Domain.Enums;
using MinimalApi.Domain.ViewModels;

namespace MinimalApi.Domain.DTOs;

public record AdministratorDTO
{
    public string Email { get; set; } = default!;
    public string Password { get; set; } = default!;
    public Profile? Profile { get; set; }

    public ValidationErrorsViewModel Validate()
    {
        var validation = new ValidationErrorsViewModel();

        if (string.IsNullOrWhiteSpace(Email))
        {
            validation.Messages.Add("Email is required.");
        }

        if (string.IsNullOrWhiteSpace(Password))
        {
            validation.Messages.Add("Password is required.");
        }

        if (Profile is null)
        {
            validation.Messages.Add("Profile is required.");
        }

        return validation;
    }
}