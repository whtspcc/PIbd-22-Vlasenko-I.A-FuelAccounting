using FuelAccounting.Repositories;
using FuelAccounting.Reports.Builders;
using Serilog;

namespace FuelAccounting.Reports;

public class PieChartPdfReport
{
    private readonly IFuelingCarRepository _fuelingCars;
    private readonly IFuelRepository _fuels;
    private readonly ILogger _logger;

    public PieChartPdfReport(IFuelingCarRepository fuelingCars,
        IFuelRepository fuels,
        ILogger logger)
    {
        _fuelingCars = fuelingCars ?? throw new ArgumentNullException(nameof(fuelingCars));
        _fuels = fuels ?? throw new ArgumentNullException(nameof(fuels));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public void Create(string path, DateTime date)
    {
        var imagePath = Path.Combine(Path.GetTempPath(), $"fuel_pie_{Guid.NewGuid():N}.png");

        try
        {
            _logger.Information("Отчет PDF: дата {Date}, путь {Path}", date, path);

            var utcFrom = date.Date.ToUniversalTime();
            var utcTo = date.Date.AddDays(1).AddTicks(-1).ToUniversalTime();

            var fuelNames = _fuels.ReadFuels().ToDictionary(f => f.Id, f => f.Name);

            var slices = _fuelingCars.ReadFuelingCars(utcFrom, utcTo)
                .Where(f => f.Liters > 0)
                .GroupBy(f => f.FuelId)
                .Select(g => new KeyValuePair<string, double>(
                    fuelNames.TryGetValue(g.Key, out var name) ? name : $"Топливо {g.Key}",
                    g.Sum(f => f.Liters)))
                .OrderByDescending(s => s.Value)
                .ToList();

            if (slices.Count == 0)
            {
                throw new InvalidOperationException("За выбранную дату заправок нет");
            }

            new PdfBuilder()
                .AddHeading($"Заправки по видам топлива за {date:dd.MM.yyyy}")
                .AddPieChart(slices, imagePath)
                .Save(path);

            _logger.Information("Отчет PDF сохранен: {Path}, видов топлива {Count}", path, slices.Count);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Ошибка при формировании отчета PDF");
            throw;
        }
        finally
        {
            if (File.Exists(imagePath))
            {
                File.Delete(imagePath);
            }
        }
    }
}