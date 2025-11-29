
using MinimalApi.Domain.ViewModels;

namespace MinimalApi.Domain.DTOs;

public record VehicleDTO
{
    public string Name { get; set; } = default!;
    public string Brand { get; set; } = default!;
    public int Year { get; set; }

    public ValidationErrorsViewModel Validate()
    {
        var validation = new ValidationErrorsViewModel();

        if (string.IsNullOrWhiteSpace(Name))
        {
            validation.Messages.Add("Name is required.");
        }

        if (string.IsNullOrWhiteSpace(Brand))
        {
            validation.Messages.Add("Brand is required.");
        }

        if (Year < 1950 || Year > DateTime.Now.Year)
        {
            validation.Messages.Add("Year must be between 1950 and the current year.");
        }

        return validation;
    }
}