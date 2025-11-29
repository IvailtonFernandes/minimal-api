namespace MinimalApi.Domain.ViewModels;

public struct HomeViewModel
{
    public string Message { get => "Welcome to Vehicles API - Minimal API"; }
    public readonly string Docs { get => "/swagger"; }
}
