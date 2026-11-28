using FuelAccounting.Entities;
using Microsoft.EntityFrameworkCore;

namespace FuelAccounting.Data;

public class DataContext : DbContext
{
    public DbSet<Car> Cars => Set<Car>();

    public DbSet<Driver> Drivers => Set<Driver>();

    public DbSet<Fuel> Fuels => Set<Fuel>();

    public DbSet<Route> Routes => Set<Route>();

    public DbSet<FuelingCar> FuelingCars => Set<FuelingCar>();

    public DbSet<FuelReplenishment> FuelReplenishments => Set<FuelReplenishment>();

    public DbSet<FuelReplenishmentItem> FuelReplenishmentItems => Set<FuelReplenishmentItem>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var password = Environment.GetEnvironmentVariable("FUEL_DB_PASSWORD")
            ?? throw new InvalidOperationException("Не задана переменная окружения FUEL_DB_PASSWORD");

        optionsBuilder.UseNpgsql(
            $"Host=localhost;Port=5432;Database=FuelAccounting;Username=postgres;Password={password}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Один-ко-многим: водитель оформляет много пополнений
        modelBuilder.Entity<FuelReplenishment>()
            .HasOne(r => r.Driver)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        // Один-ко-многим: пополнение содержит много позиций
        modelBuilder.Entity<FuelReplenishmentItem>()
            .HasOne(i => i.Replenishment)
            .WithMany(r => r.Items)
            .OnDelete(DeleteBehavior.Cascade);

        // Промежуточная таблица FuelReplenishmentItem: связывает пополнение и топливо.
        // Топливо может входить во многие пополнения, пополнение содержит много видов топлива.
        modelBuilder.Entity<FuelReplenishmentItem>()
            .HasOne(i => i.Fuel)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        // Заправка связывает водителя, автомобиль и топливо
        modelBuilder.Entity<FuelingCar>()
            .HasOne(f => f.Fuel)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<FuelingCar>()
            .HasOne(f => f.Driver)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<FuelingCar>()
            .HasOne(f => f.Car)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        // Маршрут принадлежит автомобилю
        modelBuilder.Entity<Route>()
            .HasOne(r => r.Car)
            .WithMany()
            .OnDelete(DeleteBehavior.Cascade);
    }
}