using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FuelAccounting.Entities;

public class FuelReplenishmentItem
{
    [Key]
    [Column("id")]
    public int Id { get; internal set; }

    [Column("replenishment_id")]
    public int ReplenishmentId { get; internal set; }

    [Column("fuel_id")]
    public int FuelId { get; internal set; }

    [Column("liters")]
    public double Liters { get; internal set; }

    [ForeignKey(nameof(ReplenishmentId))]
    public FuelReplenishment Replenishment { get; internal set; } = null!;

    [ForeignKey(nameof(FuelId))]
    public Fuel Fuel { get; internal set; } = null!;

    public static FuelReplenishmentItem CreateElement(int id, int fuelId, double liters)
    {
        return new FuelReplenishmentItem
        {
            Id = id,
            FuelId = fuelId,
            Liters = liters
        };
    }
}