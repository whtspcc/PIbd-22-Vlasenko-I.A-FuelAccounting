using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using FuelAccounting.Entities.Enums;

namespace FuelAccounting.Entities;

public class Driver
{
    [Key]
    [Column("id")]
    public int Id { get; internal set; }

    [Required]
    [Column("first_name")]
    public string FirstName { get; internal set; } = string.Empty;

    [Required]
    [Column("last_name")]
    public string LastName { get; internal set; } = string.Empty;

    [Column("car_category")]
    public CarCategory CarCategory { get; internal set; }

    public static Driver CreateEntity(int id, string first, string last,
        CarCategory carCategory)
    {
        return new Driver
        {
            Id = id,
            FirstName = first ?? string.Empty,
            LastName = last ?? string.Empty,
            CarCategory = carCategory
        };
    }
}