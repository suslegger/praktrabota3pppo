namespace ItSupport.EngineerDispatch.Core;

/// <summary>
/// Класс подсистемы: считает прямые расходы на выезд — топливо
/// и расходные материалы.
/// </summary>
public sealed class TravelCostCalculator
{
    private const decimal FuelPricePerLiter = 95m;
    private const decimal ConsumptionLitersPer100Km = 8m;
    private const decimal ConsumablesPerTrip = 1_200m;

    public decimal Calculate(RoutePlan route)
    {
        decimal fuel = (decimal)route.DistanceKm
                       * ConsumptionLitersPer100Km / 100m
                       * FuelPricePerLiter;
        return decimal.Round(fuel + ConsumablesPerTrip, 2);
    }
}
