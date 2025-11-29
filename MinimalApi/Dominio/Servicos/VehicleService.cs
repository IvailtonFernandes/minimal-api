using Microsoft.EntityFrameworkCore;
using MinimalApi.Domain.Entities;
using MinimalApi.Domain.Interfaces;
using MinimalApi.Infrastructure.Db;

namespace MinimalApi.Domain.Services;

public class VehicleService : IVehicleService
{
    private readonly MinimalApiContext _context;
    public VehicleService(MinimalApiContext context)
    {
        _context = context;
    }

    public List<Vehicle> GetAll(int? page = 1, string? name = null, string? brand = null)
    {
        var query = _context.Vehicles.AsQueryable();

        if (string.IsNullOrEmpty(name) == false)
        {
            query = query.Where(v => EF.Functions.Like(v.Name.ToLower(), $"%{name}%"));
        }

        if (string.IsNullOrEmpty(brand) == false)
        {
            query = query.Where(v => EF.Functions.Like(v.Brand.ToLower(), $"%{brand}%"));
        }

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

    public Vehicle? GetById(int id)
    {
        return _context.Vehicles.Find(id);
    }

    public void Create(Vehicle vehicle)
    {
        _context.Vehicles.Add(vehicle);
        _context.SaveChanges();
    }

    public void Update(Vehicle vehicle)
    {
        _context.Vehicles.Update(vehicle);
        _context.SaveChanges();
    }

    public void Delete(Vehicle vehicle)
    {
        _context.Vehicles.Remove(vehicle);
        _context.SaveChanges();
    }
}