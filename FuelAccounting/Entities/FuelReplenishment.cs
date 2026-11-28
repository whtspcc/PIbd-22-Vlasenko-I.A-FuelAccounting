using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FuelAccounting.Entities;

public class FuelReplenishment
{
    [Key]
    [Column("id")]
    public int Id { get; internal set; }

    [Column("driver_id")]
    public int DriverId { get; internal set; }

    [Column("date_receipt")]
    public DateTime DateReceipt { get; internal set; }

    [ForeignKey(nameof(DriverId))]
    public Driver Driver { get; internal set; } = null!;

    public List<FuelReplenishmentItem> Items { get; internal set; } = new();

    public static FuelReplenishment CreateOperation(int id, int driverId,
        IEnumerable<FuelReplenishmentItem> items)
    {
        return new FuelReplenishment
        {
            Id = id,
            DriverId = driverId,
            DateReceipt = DateTime.UtcNow,
            Items = items.ToList()
        };
    }
}