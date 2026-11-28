using FuelAccounting.Data;
using FuelAccounting.Entities;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace FuelAccounting.Repositories.Implementations;

internal class FuelingCarRepository : IFuelingCarRepository
{
    private readonly DataContext _context;
    private readonly ILogger _logger;

    public FuelingCarRepository(DataContext context, ILogger logger)
    {
        _context = context;
        _logger = logger;
    }

    public IEnumerable<FuelingCar> ReadFuelingCars(DateTime? dateFrom = null,
        DateTime? dateTo = null, int? fuelId = null, int? driverId = null, int? carId = null)
    {
        _logger.Information("Чтение заправок с фильтрами");

        var query = _context.FuelingCars.AsNoTracking().AsQueryable();

        if (dateFrom.HasValue)
        {
            query = query.Where(f => f.FuelingDate >= dateFrom.Value);
        }

        if (dateTo.HasValue)
        {
            query = query.Where(f => f.FuelingDate <= dateTo.Value);
        }

        if (fuelId.HasValue)
        {
            query = query.Where(f => f.FuelId == fuelId.Value);
        }

        if (driverId.HasValue)
        {
            query = query.Where(f => f.DriverId == driverId.Value);
        }

        if (carId.HasValue)
        {
            query = query.Where(f => f.CarId == carId.Value);
        }

        return query.OrderByDescending(f => f.FuelingDate).ToList();
    }

    public void CreateFuelingCar(FuelingCar fuelingCar)
    {
        _logger.Information(
            "Создание заправки: водитель {DriverId}, автомобиль {CarId}, топливо {FuelId}, литров {Liters}",
            fuelingCar.DriverId, fuelingCar.CarId, fuelingCar.FuelId, fuelingCar.Liters);

        try
        {
            _context.FuelingCars.Add(fuelingCar);
            _context.SaveChanges();
        }
        catch (DbUpdateException ex)
        {
            var details = ex.InnerException?.Message ?? ex.Message;
            _logger.Error(ex, "Не удалось сохранить заправку: {Details}", details);
            throw new InvalidOperationException($"Не удалось сохранить заправку: {details}", ex);
        }
    }
}