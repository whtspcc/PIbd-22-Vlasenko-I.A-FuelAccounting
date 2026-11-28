using FuelAccounting.Data;
using FuelAccounting.Entities;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace FuelAccounting.Repositories.Implementations;

internal class DriverRepository : IDriverRepository
{
    private readonly DataContext _context;
    private readonly ILogger _logger;

    public DriverRepository(DataContext context, ILogger logger)
    {
        _context = context;
        _logger = logger;
    }

    public IEnumerable<Driver> ReadDrivers()
    {
        _logger.Information("Чтение списка водителей");
        return _context.Drivers.AsNoTracking().ToList();
    }

    public Driver ReadDriverById(int id)
    {
        _logger.Information("Чтение водителя с Id {Id}", id);
        return _context.Drivers.AsNoTracking().FirstOrDefault(d => d.Id == id);
    }

    public void CreateDriver(Driver driver)
    {
        _logger.Information("Создание водителя {LastName}", driver.LastName);
        _context.Drivers.Add(driver);
        _context.SaveChanges();
    }

    public void UpdateDriver(Driver driver)
    {
        _logger.Information("Изменение водителя с Id {Id}", driver.Id);
        _context.Drivers.Update(driver);
        _context.SaveChanges();
    }

    public void DeleteDriver(int id)
    {
        _logger.Information("Удаление водителя с Id {Id}", id);
        var driver = _context.Drivers.Find(id)
            ?? throw new InvalidOperationException($"Водитель с Id {id} не найден");
        _context.Drivers.Remove(driver);

        try
        {
            _context.SaveChanges();
        }
        catch (DbUpdateException ex)
        {
            _logger.Error(ex, "Не удалось удалить водителя с Id {Id}", id);
            throw new InvalidOperationException("Нельзя удалить водителя: на него есть записи");
        }
    }
}