using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FuelAccounting.Entities;

// класс связка, здесь и реализовывается связь многие-ко-многим,
// т.е. водитель через FuelingCar связан с несколькими автомобилями, а автомобиль связан с несколькими водителями
// каждая запись FuelingCar фиксирует одну пару «водитель — автомобиль» вместе с топливом и литрами,
// а одна и та же пара может встречаться во многих записях.
public class FuelingCar
{
    [Key]
    [Column("id")]
    public int Id { get; internal set; }

    [Column("fuel_id")]
    public int FuelId { get; internal set; }

    [Column("driver_id")]
    public int DriverId { get; internal set; }

    [Column("car_id")]
    public int CarId { get; internal set; }

    [Column("fueling_date")]
    public DateTime FuelingDate { get; internal set; }

    [Column("liters")]
    public double Liters { get; internal set; }

    [ForeignKey(nameof(FuelId))]
    public Fuel Fuel { get; internal set; } = null!;

    [ForeignKey(nameof(DriverId))]
    public Driver Driver { get; internal set; } = null!;

    [ForeignKey(nameof(CarId))]
    public Car Car { get; internal set; } = null!;

    public static FuelingCar CreateOperation(int id, int fuelId, int driverId,
        int carId, double liters)
    {
        return new FuelingCar
        {
            Id = id,
            FuelId = fuelId,
            DriverId = driverId,
            CarId = carId,
            FuelingDate = DateTime.UtcNow,
            Liters = liters
        };
    }
}