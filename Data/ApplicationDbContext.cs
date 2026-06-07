using Microsoft.EntityFrameworkCore;
using vehicle.Models;

namespace vehicle.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Vehicle> Vehicles { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.HasKey(v => v.RegistrationNumber);

            entity.Property(v => v.RegistrationNumber)
                  .HasMaxLength(20)
                  .IsRequired();

            entity.Property(v => v.OwnerName)
                  .HasMaxLength(100)
                  .IsRequired();

            entity.Property(v => v.Address)
                  .IsRequired();

            entity.Property(v => v.VehicleBrand)
                  .IsRequired();

            entity.Property(v => v.VehicleColor)
                  .IsRequired();

            entity.Property(v => v.FuelType)
                  .IsRequired();
        });
    }
}
