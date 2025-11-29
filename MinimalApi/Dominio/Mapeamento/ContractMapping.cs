using MinimalApi.Domain.Entities;
using MinimalApi.Domain.Enums;
using MinimalApi.Domain.ViewModels;

namespace MinimalApi.Domain.Mapping;

public static class ContractMapping
{
    public static AdministratorViewModel ToViewModel(this Administrator administrator)
    {
        return new AdministratorViewModel
        {
            Id = administrator.Id,
            Email = administrator.Email,
            Profile = administrator.Profile
        };
    }

    public static List<AdministratorViewModel> ToViewModel(this List<Administrator> administrators)
    {
        return administrators.Select(a => a.ToViewModel()).ToList();
    }
}