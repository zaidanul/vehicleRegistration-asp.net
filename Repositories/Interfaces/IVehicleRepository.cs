using vehicle.Models;

namespace vehicle.Repositories.Interfaces;
public interface IVehicleRepository
{
    Task<IEnumerable<Vehicle>> GetAllAsync();
    Task<Vehicle?> GetByRegistrationNumberAsync(string registrationNumber);
    Task<IEnumerable<Vehicle>> SearchAsync(string? registrationNumber, string? ownerName);
    Task AddAsync(Vehicle vehicle);
    Task UpdateAsync(Vehicle vehicle);
    Task DeleteAsync(string registrationNumber);
    Task<bool> ExistsAsync(string registrationNumber);
}
