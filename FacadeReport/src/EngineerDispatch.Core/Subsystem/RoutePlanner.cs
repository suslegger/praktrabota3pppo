namespace ItSupport.EngineerDispatch.Core;

/// <summary>
/// Класс подсистемы: строит маршрут до АРМ по его адресу.
/// Для неизвестного адреса используется резервный маршрут.
/// </summary>
public sealed class RoutePlanner
{
    private readonly Dictionary<string, RoutePlan> _routes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Москва, ул. Тверская, 12"] = new(4.2, 15),
        ["Москва, ул. Арбат, 20"] = new(6.1, 18),
        ["Москва, Ленинградский пр-т, 39"] = new(9.3, 26)
    };

    public RoutePlan Build(string address)
        => _routes.TryGetValue(address.Trim(), out var route)
            ? route
            : new RoutePlan(12.0, 35);
}
