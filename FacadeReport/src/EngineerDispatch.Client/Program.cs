using System.Globalization;
using System.Text;
using ItSupport.EngineerDispatch.Core;

namespace ItSupport.EngineerDispatch.Client;

/// <summary>
/// Клиент модуля планирования выездов. Работает только с фасадом
/// EngineerDispatchFacade и не знает о классах подсистемы.
/// </summary>
internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");

        var dispatch = new EngineerDispatchFacade();

        Console.WriteLine("=== Модуль планирования выездов инженеров к неисправным АРМ ===");
        Console.WriteLine();
        Console.WriteLine("Инцидент  | АРМ      | Неисправность | Адрес                                    | Решение               | Маршрут         | Стоимость, руб.");
        Console.WriteLine(new string('-', 148));

        dispatch.PrintPlan(dispatch.PlanTrip(new EngineerTripRequest(
            "TCK-1003", "WS-310", "Москва, ул. Тверская, 12", "OVERHEAT")));

        dispatch.PrintPlan(dispatch.PlanTrip(new EngineerTripRequest(
            "TCK-1011", "WS-407", "Москва, ул. Арбат, 20", "NETWORK")));

        dispatch.PrintPlan(dispatch.PlanTrip(new EngineerTripRequest(
            "TCK-1018", "SRV-02", "Москва, Ленинградский пр-т, 39", "POWER")));
    }
}
