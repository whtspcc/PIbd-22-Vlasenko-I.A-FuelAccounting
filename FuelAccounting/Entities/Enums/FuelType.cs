namespace FuelAccounting.Entities.Enums
{
    [Flags]
    public enum FuelType
    {
        None = 0, // 0000

        AI92 = 1, // 0001

        AI95 = 2, // 0010

        Diesel = 3, // 0100

        Gas = 8 // 1000
    }
}
