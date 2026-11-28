using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using FuelAccounting.Entities.Enums;

namespace FuelAccounting.Entities;

public class Car
{
    [Key]
    [Column("id")]
    public int Id { get; internal set; }

    [Required]
    [Column("license_plate")]
    public string LicensePlate { get; internal set; } = string.Empty;

    [Required]
    [Column("model")]
    public string Model { get; internal set; } = string.Empty;

    [Column("car_category")]
    public CarCategory CarCategory { get; internal set; }

    [Column("tank_capacity")]
    public double TankCapacity { get; internal set; }

    public static Car CreateEntity(int id, string licensePlate, string model,
        CarCategory carCategory, double tankCapacity)
    {
        return new Car
        {
            Id = id,
            LicensePlate = licensePlate ?? string.Empty,
            Model = model ?? string.Empty,
            CarCategory = carCategory,
            TankCapacity = tankCapacity
        };
    }
}