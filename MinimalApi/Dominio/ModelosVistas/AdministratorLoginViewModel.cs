namespace MinimalApi.Domain.ModelViews;

public class AdministratorLoginViewModel
{
    public string Email { get; set; } = default!;
    public string Profile { get; set; } = default!;
    public string Token { get; set; } = default!;
}