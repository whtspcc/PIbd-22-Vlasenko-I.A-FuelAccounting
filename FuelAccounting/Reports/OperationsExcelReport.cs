using FuelAccounting.Repositories;
using FuelAccounting.Reports.Builders;
using Serilog;

namespace FuelAccounting.Reports;

public class OperationsExcelReport
{
    private readonly IDriverRepository _drivers;
    private readonly IFuelingCarRepository _fuelingCars;
    private readonly IFuelReplenishmentRepository _replenishments;
    private readonly ILogger _logger;

    public OperationsExcelReport(IDriverRepository drivers,
        IFuelingCarRepository fuelingCars,
        IFuelReplenishmentRepository replenishments,
        ILogger logger)
    {
        _drivers = drivers ?? throw new ArgumentNullException(nameof(drivers));
        _fuelingCars = fuelingCars ?? throw new ArgumentNullException(nameof(fuelingCars));
        _replenishments = replenishments ?? throw new ArgumentNullException(nameof(replenishments));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public void Create(string path, int driverId, DateTime from, DateTime to)
    {
        try
        {
            _logger.Information(
                "Отчет Excel: водитель {DriverId}, период с {From} по {To}, путь {Path}",
                driverId, from, to, path);

            if (from > to)
            {
                throw new ArgumentException("Дата начала позже даты окончания");
            }

            var driver = _drivers.ReadDriverById(driverId)
                ?? throw new InvalidOperationException($"Водитель с Id {driverId} не найден");

            var utcFrom = from.Date.ToUniversalTime();
            var utcTo = to.Date.AddDays(1).AddTicks(-1).ToUniversalTime();

            var fueling = _fuelingCars.ReadFuelingCars(utcFrom, utcTo, driverId: driverId)
                .Where(f => f.Liters > 0)
                .GroupBy(f => f.FuelingDate.ToLocalTime().Date)
                .ToDictionary(g => g.Key, g => g.Sum(f => f.Liters));

            var replenishment = _replenishments.ReadFuelReplenishments(utcFrom, utcTo, driverId: driverId)
                .GroupBy(r => r.DateReceipt.ToLocalTime().Date)
                .ToDictionary(g => g.Key, g => g.Sum(r => r.Items.Sum(i => i.Liters)));

            var dates = fueling.Keys.Union(replenishment.Keys).OrderBy(d => d).ToList();

            var rows = dates
                .Select(d => (IList<string>)new[]
                {
                    d.ToString("dd.MM.yyyy"),
                    fueling.GetValueOrDefault(d).ToString("F1"),
                    replenishment.GetValueOrDefault(d).ToString("F1")
                })
                .ToList();

            var builder = new ExcelBuilder()
                .SetColumnWidths(new double[] { 16, 22, 22 })
                .AddHeading($"Операции водителя: {driver.LastName} {driver.FirstName}")
                .AddTable(new[] { "Дата", "Заправка, л", "Пополнение, л" }, rows)
                .AddTotalRow("Итого", new double?[]
                {
                    null,
                    fueling.Values.Sum(),
                    replenishment.Values.Sum()
                });

            builder.Save(path);
            _logger.Information("Отчет Excel сохранен: {Path}, строк {Count}", path, rows.Count);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Ошибка при формировании отчета Excel");
            throw;
        }
    }
}