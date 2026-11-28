using FuelAccounting.Entities.Enums;

namespace FuelAccounting.Reports;

public static class ReportLabels
{
    public static string CarCategoryName(CarCategory category) => category switch
    {
        CarCategory.Light => "Легковой",
        CarCategory.Cargo => "Грузовой",
        CarCategory.Bus => "Автобус",
        _ => "Не задана"
    };

    public static string FuelTypeNames(FuelType fuelType)
    {
        var names = new List<string>();
        if (fuelType.HasFlag(FuelType.AI92)) names.Add("АИ-92");
        if (fuelType.HasFlag(FuelType.AI95)) names.Add("АИ-95");
        if (fuelType.HasFlag(FuelType.Diesel)) names.Add("Дизель");
        if (fuelType.HasFlag(FuelType.Gas)) names.Add("Газ");

        return names.Count == 0 ? "Не задан" : string.Join(", ", names);
    }
}