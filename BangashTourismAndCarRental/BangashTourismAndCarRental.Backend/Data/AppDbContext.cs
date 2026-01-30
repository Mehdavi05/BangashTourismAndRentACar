
using BangashTourismAndCarRental.Backend.Models.DomainModels;

namespace BangashTourismAndCarRental.Backend.Data;

using Microsoft.EntityFrameworkCore;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();
    public DbSet<Car> Cars => Set<Car>();
    public DbSet<TourPackage> TourPackages => Set<TourPackage>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<WhatsAppLead> WhatsAppLeads => Set<WhatsAppLead>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Booking>()
            .HasOne(b => b.TourPackage)
            .WithMany()
            .HasForeignKey(b => b.TourId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Car)
            .WithMany()
            .HasForeignKey(b => b.CarId)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Seed some cars
        modelBuilder.Entity<Car>().HasData(
            new Car {
                CarId = 1,
                Name = "Toyota Corolla",
                Brand = "Toyota",
                Model = "2018",
                PricePerDay = 120m,
                IsAvailable = true,
                CreatedAt = new DateTime(2026, 1, 1) // ✅ Fixed value
            },
            new Car {
                CarId = 2,
                Name = "Honda Civic",
                Brand = "Honda",
                Model = "2020",
                PricePerDay = 140m,
                IsAvailable = true,
                CreatedAt = new DateTime(2026, 1, 1)
            },
            new Car {
                CarId = 3,
                Name = "Nissan Altima",
                Brand = "Nissan",
                Model = "2024",
                PricePerDay = 130m,
                IsAvailable = true,
                CreatedAt = new DateTime(2026, 1, 1)
            }
        );
        
        modelBuilder.Entity<AdminUser>().HasData(
            new AdminUser
            {
                AdminId = 1,
                FullName = "Super Admin",
                Email = "admin@example.com",
                PasswordHash = "123456",   // For testing; later hash it
                Role = "Admin",
                IsActive = true,
                CreatedAt = new DateTime(2026, 1, 29)
            }
        );
    }
}