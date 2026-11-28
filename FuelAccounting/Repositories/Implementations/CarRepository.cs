using FuelAccounting.Data;
using FuelAccounting.Entities;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace FuelAccounting.Repositories.Implementations;

internal class CarRepository : ICarRepository
{
    private readonly DataContext _context;
    private readonly ILogger _logger;

    public CarRepository(DataContext context, ILogger logger)
    {
        _context = context;
        _logger = logger;
    }

    public IEnumerable<Car> ReadCars()
    {
        _logger.Information("Чтение списка автомобилей");
        return _context.Cars.AsNoTracking().ToList();
    }

    public Car ReadCarById(int id)
    {
        _logger.Information("Чтение автомобиля с Id {Id}", id);
        return _context.Cars.AsNoTracking().FirstOrDefault(c => c.Id == id);
    }

    public void CreateCar(Car car)
    {
        _logger.Information("Создание автомобиля {LicensePlate}", car.LicensePlate);
        _context.Cars.Add(car);
        _context.SaveChanges();
    }

    public void UpdateCar(Car car)
    {
        _logger.Information("Изменение автомобиля с Id {Id}", car.Id);
        _context.Cars.Update(car);
        _context.SaveChanges();
    }

    public void DeleteCar(int id)
    {
        _logger.Information("Удаление автомобиля с Id {Id}", id);
        var car = _context.Cars.Find(id)
            ?? throw new InvalidOperationException($"Автомобиль с Id {id} не найден");
        _context.Cars.Remove(car);

        try
        {
            _context.SaveChanges();
        }
        catch (DbUpdateException ex)
        {
            _logger.Error(ex, "Не удалось удалить автомобиль с Id {Id}", id);
            throw new InvalidOperationException("Нельзя удалить автомобиль: на него есть записи");
        }
    }
}