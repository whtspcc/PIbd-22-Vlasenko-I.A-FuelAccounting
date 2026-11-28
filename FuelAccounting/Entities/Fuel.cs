using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using FuelAccounting.Entities.Enums;

namespace FuelAccounting.Entities;

public class Fuel
{
    [Key]
    [Column("id")]
    public int Id { get; internal set; }

    [Column("fuel_type")]
    public FuelType FuelType { get; internal set; }

    [Required]
    [Column("name")]
    public string Name { get; internal set; } = string.Empty;

    [Column("description")]
    public string Description { get; internal set; } = string.Empty;

    public static Fuel CreateEntity(int id, FuelType fuelType, string name,
        string description)
    {
        return new Fuel
        {
            Id = id,
            FuelType = fuelType,
            Name = name ?? string.Empty,
            Description = description ?? string.Empty
        };
    }
}