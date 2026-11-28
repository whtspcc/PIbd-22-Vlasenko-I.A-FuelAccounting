using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FuelAccounting.Entities;

public class Route
{
    [Key]
    [Column("id")]
    public int Id { get; internal set; }

    [Column("car_id")]
    public int CarId { get; internal set; }

    [Required]
    [Column("name")]
    public string Name { get; internal set; } = string.Empty;

    [Column("start_point")]
    public string StartPoint { get; internal set; } = string.Empty;

    [Column("end_point")]
    public string EndPoint { get; internal set; } = string.Empty;

    [Column("distance")]
    public double Distance { get; internal set; }

    [ForeignKey(nameof(CarId))]
    public Car Car { get; internal set; } = null!;

    public static Route CreateEntity(int id, int carId, string name,
        string startPoint, string endPoint, double distance)
    {
        return new Route
        {
            Id = id,
            CarId = carId,
            Name = name ?? string.Empty,
            StartPoint = startPoint ?? string.Empty,
            EndPoint = endPoint ?? string.Empty,
            Distance = distance
        };
    }
}