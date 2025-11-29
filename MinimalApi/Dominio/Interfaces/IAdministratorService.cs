using MinimalApi.Domain.DTOs;
using MinimalApi.Domain.Entities;
using MinimalApi.Domain.ModelViews;

namespace MinimalApi.Domain.Interfaces;

public interface IAdministratorService
{
    AdministratorLoginViewModel? Login(LoginDTO loginDTO);
    List<Administrator> GetAll(int? page = 1);
    Administrator? GetById(int id);
    void Create(Administrator administrator);
}