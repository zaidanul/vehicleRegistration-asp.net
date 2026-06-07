using Microsoft.EntityFrameworkCore;
using vehicle.Data;
using vehicle.Models;
using vehicle.Repositories.Interfaces;

namespace vehicle.Repositories.Implementations;
public class VehicleRepository(ApplicationDbContext context) : IVehicleRepository
{
    public async Task<IEnumerable<Vehicle>> GetAllAsync() =>
        await context.Vehicles
            .OrderBy(v => v.RegistrationNumber)
            .ToListAsync();

    public Task<Vehicle?> GetByRegistrationNumberAsync(string registrationNumber) =>
        context.Vehicles.FindAsync(registrationNumber).AsTask();

    public async Task<IEnumerable<Vehicle>> SearchAsync(string? registrationNumber, string? ownerName)
    {
        var query = context.Vehicles.AsQueryable();

        if (!string.IsNullOrWhiteSpace(registrationNumber))
        {
            query = query.Where(v =>
                EF.Functions.Like(v.RegistrationNumber, $"%{registrationNumber}%"));
        }

        if (!string.IsNullOrWhiteSpace(ownerName))
        {
            query = query.Where(v =>
                EF.Functions.Like(v.OwnerName, $"%{ownerName}%"));
        }

        return await query.OrderBy(v => v.RegistrationNumber).ToListAsync();
    }

    public async Task AddAsync(Vehicle vehicle)
    {
        await context.Vehicles.AddAsync(vehicle);
        await context.SaveChangesAsync();
    }

    public Task UpdateAsync(Vehicle vehicle)
    {
        _ = context.Vehicles.Update(vehicle);
        return context.SaveChangesAsync();
    }

    public async Task DeleteAsync(string registrationNumber)
    {
        var vehicle = await context.Vehicles.FindAsync(registrationNumber);
        if (vehicle != null)
        {
            context.Vehicles.Remove(vehicle);
            await context.SaveChangesAsync();
        }
    }

    public Task<bool> ExistsAsync(string registrationNumber) =>
        context.Vehicles.AnyAsync(v => v.RegistrationNumber == registrationNumber);
}
