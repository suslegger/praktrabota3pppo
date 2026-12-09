using ItSupport.StateReport.Domain;

namespace ItSupport.StateReport.Services;

/// <summary>
/// Демонстрационный построитель маршрута. Если АРМ и оператор находятся
/// в одном месте, маршрут не строится.
/// </summary>
public sealed class RoutePlanner : IRoutePlanner
{
    public string BuildRoute(Location from, Location to)
    {
        if (from == to)
        {
            return "АРМ и оператор системы находятся в одном месте — маршрут не требуется.";
        }

        int fromZone = Zone(from.Building);
        int toZone = Zone(to.Building);
        int fromRoom = int.TryParse(from.Room, out int a) ? a : 0;
        int toRoom = int.TryParse(to.Room, out int b) ? b : 0;
        int distance = 1 + Math.Abs(fromZone - toZone) + Math.Abs(fromRoom - toRoom) / 100;
        int minutes = distance * 3;
        return $"Маршрут построен: {from} -> {to}. " +
               $"Расстояние {distance} км, время в пути {minutes} мин.";
    }

    private static int Zone(string building)
    {
        if (building.Contains('Б')) return 4;
        if (building.Contains('В')) return 7;
        return 0;
    }
}
