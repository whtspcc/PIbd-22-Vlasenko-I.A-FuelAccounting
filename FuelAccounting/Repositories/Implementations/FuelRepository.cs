using FuelAccounting.Data;
using FuelAccounting.Entities;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace FuelAccounting.Repositories.Implementations;

internal class FuelRepository : IFuelRepository
{
    private readonly DataContext _context;
    private readonly ILogger _logger;

    public FuelRepository(DataContext context, ILogger logger)
    {
        _context = context;
        _logger = logger;
    }

    public IEnumerable<Fuel> ReadFuels()
    {
        _logger.Information("Чтение списка топлива");
        return _context.Fuels.AsNoTracking().ToList();
    }

    public Fuel ReadFuelById(int id)
    {
        _logger.Information("Чтение топлива с Id {Id}", id);
        return _context.Fuels.AsNoTracking().FirstOrDefault(f => f.Id == id);
    }

    public void CreateFuel(Fuel fuel)
    {
        _logger.Information("Создание топлива {Name}", fuel.Name);
        _context.Fuels.Add(fuel);
        _context.SaveChanges();
    }

    public void UpdateFuel(Fuel fuel)
    {
        _logger.Information("Изменение топлива с Id {Id}", fuel.Id);
        _context.Fuels.Update(fuel);
        _context.SaveChanges();
    }

    public void DeleteFuel(int id)
    {
        _logger.Information("Удаление топлива с Id {Id}", id);
        var fuel = _context.Fuels.Find(id)
            ?? throw new InvalidOperationException($"Топливо с Id {id} не найдено");
        _context.Fuels.Remove(fuel);

        try
        {
            _context.SaveChanges();
        }
        catch (DbUpdateException ex)
        {
            _logger.Error(ex, "Не удалось удалить топливо с Id {Id}", id);
            throw new InvalidOperationException("Нельзя удалить топливо: оно используется в записях");
        }
    }
}