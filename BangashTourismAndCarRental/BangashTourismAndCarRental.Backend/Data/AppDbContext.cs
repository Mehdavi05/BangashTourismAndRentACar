
using BangashRentACar.Backend.Models;

namespace BangashRentACar.Backend.Data;

using Microsoft.EntityFrameworkCore;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Car> Cars => Set<Car>();
    public DbSet<TourPackage> TourPackages => Set<TourPackage>();
    public DbSet<Booking> Bookings => Set<Booking>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Car)
            .WithMany()
            .HasForeignKey(b => b.CarId);

        modelBuilder.Entity<Booking>()
            .HasOne(b => b.TourPackage)
            .WithMany()
            .HasForeignKey(b => b.TourPackageId);

        // Seed some cars
        modelBuilder.Entity<Car>().HasData(
            new Car { Id = 1, Name = "Toyota Corolla", Brand = "Toyota", Model = "2018", PricePerDay = 120m, Available = true },
            new Car { Id = 2, Name = "Honda Civic", Brand = "Honda", Model = "2020", PricePerDay = 140m, Available = true },
            new Car { Id = 3, Name = "Nissan Altima", Brand = "Nissan", Model = "2024", PricePerDay = 130m, Available = true }
        );

    }
}