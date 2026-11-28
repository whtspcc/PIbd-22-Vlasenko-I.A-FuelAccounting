using FuelAccounting.Reports;
using FuelAccounting.Repositories;
using Serilog;

public class ReferenceWordReport
{
    private readonly ICarRepository _cars;
    private readonly IDriverRepository _drivers;
    private readonly IFuelRepository _fuels;
    private readonly ILogger _logger;

    public ReferenceWordReport(ICarRepository cars, IDriverRepository drivers,
        IFuelRepository fuels, ILogger logger)
    {
        _cars = cars;
        _drivers = drivers;
        _fuels = fuels;
        _logger = logger;
    }

    public void Create(string path, bool withCars, bool withDrivers, bool withFuels)
    {
        try
        {
            _logger.Information("Отчет Word: автомобили {Cars}, водители {Drivers}, топливо {Fuels}",
                withCars, withDrivers, withFuels);

            var builder = new WordBuilder().AddHeading("Справочники");

            if (withCars)
            {
                builder.AddHeading("Автомобили").AddTable(
                    new[] { "Госномер", "Модель", "Категория" },
                    _cars.ReadCars().Select(c => (IList<string>)new[]
                        { c.LicensePlate, c.Model, c.CarCategory.ToString() }).ToList(),
                    new[] { 3000, 3000, 3000 });
            }

            if (withDrivers)
            {
                var rows = _drivers.ReadDrivers()
                    .Select(d => (IList<string>)new[]
                    {
            d.FirstName,
            d.LastName,
            ReportLabels.CarCategoryName(d.CarCategory)
                    })
                    .ToList();

                builder.AddHeading("Водители")
                    .AddTable(new[] { "Имя", "Фамилия", "Категория" },
                        rows, new[] { 3000, 3000, 3000 });
            }

            if (withFuels)
            {
                var rows = _fuels.ReadFuels()
                    .Select(f => (IList<string>)new[]
                    {
            f.Name,
            ReportLabels.FuelTypeNames(f.FuelType),
            f.Description
                    })
                    .ToList();

                builder.AddHeading("Топливо")
                    .AddTable(new[] { "Название", "Тип топлива", "Описание" },
                        rows, new[] { 2400, 2400, 4800 });
            }

            builder.Save(path);
            _logger.Information("Отчет Word сохранен: {Path}", path);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Ошибка при формировании отчета Word");
            throw;
        }
    }
}