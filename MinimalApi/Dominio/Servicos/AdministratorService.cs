using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using MinimalApi.Domain.DTOs;
using MinimalApi.Domain.Entities;
using MinimalApi.Domain.Interfaces;
using MinimalApi.Domain.ModelViews;
using MinimalApi.Infrastructure.Db;

namespace MinimalApi.Domain.Services;

public class AdministratorService : IAdministratorService
{
    private readonly MinimalApiContext _context;
    private readonly IConfiguration _configuration;

    public AdministratorService(MinimalApiContext context, IConfiguration configuration)
    {
        _configuration = configuration;
        _context = context;
    }

    public AdministratorLoginViewModel? Login(LoginDTO loginDTO)
    {
        var adm = _context.Administrators
            .FirstOrDefault(a => a.Email == loginDTO.Email && a.Password == loginDTO.Password);

        if (adm is null)
        {
            return null;
        }

        var token = GenerateJwtToken(adm);

        var loggedInAdm = new AdministratorLoginViewModel
        {
            Email = adm.Email,
            Profile = adm.Profile,
            Token = token
        };

        return loggedInAdm;
    }

    public List<Administrator> GetAll(int? page = 1)
    {
        var query = _context.Administrators.AsQueryable();

        if (page is null or < 1)
        {
            page = 1;
        }

        int itensPerPage = 10;

        return query
            .Skip(((int)page - 1) * itensPerPage)
            .Take(itensPerPage)
            .ToList();
    }

    public Administrator? GetById(int id)
    {
        return _context.Administrators.Find(id);
    }

    public void Create(Administrator administrator)
    {
        _context.Administrators.Add(administrator);
        _context.SaveChanges();
    }

    private string GenerateJwtToken(Administrator administrator)
    {
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.GetValue<string>("Jwt:Key")!));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim("Email", administrator.Email),
            new Claim("Profile", administrator.Profile),
            new Claim(ClaimTypes.Role, administrator.Profile)
        };

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.Now.AddHours(1),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}