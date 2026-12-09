using ItSupport.StateReport.Domain;

namespace ItSupport.StateReport.Services;

/// <summary>
/// Построитель маршрута от оператора до неисправного АРМ.
/// </summary>
public interface IRoutePlanner
{
    string BuildRoute(Location from, Location to);
}
