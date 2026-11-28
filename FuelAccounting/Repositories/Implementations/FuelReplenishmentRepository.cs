using FuelAccounting.Data;
using FuelAccounting.Entities;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace FuelAccounting.Repositories.Implementations;

internal class FuelReplenishmentRepository : IFuelReplenishmentRepository
{
    private readonly DataContext _context;
    private readonly ILogger _logger;

    public FuelReplenishmentRepository(DataContext context, ILogger logger)
    {
        _context = context;
        _logger = logger;
    }

    public IEnumerable<FuelReplenishment> ReadFuelReplenishments(DateTime? dateFrom = null,
        DateTime? dateTo = null, int? fuelId = null, int? driverId = null)
    {
        _logger.Information("Чтение пополнений с фильтрами");

        var query = _context.FuelReplenishments
            .AsNoTracking()
            .Include(r => r.Items)
            .AsQueryable();

        if (dateFrom.HasValue)
        {
            query = query.Where(r => r.DateReceipt >= dateFrom.Value);
        }

        if (dateTo.HasValue)
        {
            query = query.Where(r => r.DateReceipt <= dateTo.Value);
        }

        if (driverId.HasValue)
        {
            query = query.Where(r => r.DriverId == driverId.Value);
        }

        if (fuelId.HasValue)
        {
            query = query.Where(r => r.Items.Any(i => i.FuelId == fuelId.Value));
        }

        return query.OrderByDescending(r => r.DateReceipt).ToList();
    }

    public void CreateFuelReplenishment(FuelReplenishment fuelReplenishment)
    {
        _logger.Information(
            "Создание пополнения: водитель {DriverId}, позиций {Count}",
            fuelReplenishment.DriverId, fuelReplenishment.Items.Count);

        using var transaction = _context.Database.BeginTransaction();
        try
        {
            _context.FuelReplenishments.Add(fuelReplenishment);
            _context.SaveChanges();
            transaction.Commit();
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            _logger.Error(ex, "Ошибка при сохранении пополнения, транзакция отменена");
            throw;
        }
    }

    public void DeleteFuelReplenishment(int id)
    {
        _logger.Information("Удаление пополнения с Id {Id}", id);

        var replenishment = _context.FuelReplenishments
            .Include(r => r.Items)
            .FirstOrDefault(r => r.Id == id)
            ?? throw new InvalidOperationException($"Пополнение с Id {id} не найдено");

        using var transaction = _context.Database.BeginTransaction();
        try
        {
            _context.FuelReplenishments.Remove(replenishment);
            _context.SaveChanges();
            transaction.Commit();
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            _logger.Error(ex, "Ошибка при удалении пополнения с Id {Id}", id);
            throw;
        }
    }
}