namespace ItSupport.EngineerDispatch.Core;

/// <summary>
/// Фасад модуля планирования выездов инженеров к неисправным АРМ.
/// Объединяет диагностику, построение маршрута, расчёт стоимости и
/// уведомление. Клиент работает только с этим классом.
/// </summary>
public sealed class EngineerDispatchFacade
{
    private readonly DiagnosticsService _diagnostics = new();
    private readonly RoutePlanner _routes = new();
    private readonly TravelCostCalculator _cost = new();
    private readonly EngineerNotifier _notifier = new();

    public EngineerTripPlan PlanTrip(EngineerTripRequest request)
    {
        Validate(request);

        if (_diagnostics.CanFixRemotely(request.FaultCode))
        {
            return new EngineerTripPlan(
                request.IncidentId,
                request.WorkstationId,
                request.Address,
                request.FaultCode,
                "Удалённое устранение",
                0,
                0,
                0m,
                "Выезд не требуется: неисправность устраняется удалённо.");
        }

        RoutePlan route = _routes.Build(request.Address);
        decimal cost = _cost.Calculate(route);

        var plan = new EngineerTripPlan(
            request.IncidentId,
            request.WorkstationId,
            request.Address,
            request.FaultCode,
            "Выезд инженера",
            route.DistanceKm,
            route.TravelMinutes,
            cost,
            string.Empty);

        return plan with { Notification = _notifier.Notify(request.WorkstationId, plan) };
    }

    public void PrintPlan(EngineerTripPlan plan) => Console.WriteLine(plan);

    private static void Validate(EngineerTripRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.IncidentId))
            throw new ArgumentException("Не указан номер инцидента.", nameof(request));
        if (string.IsNullOrWhiteSpace(request.WorkstationId))
            throw new ArgumentException("Не указан идентификатор АРМ.", nameof(request));
        if (string.IsNullOrWhiteSpace(request.Address))
            throw new ArgumentException("Не указан адрес АРМ.", nameof(request));
        if (string.IsNullOrWhiteSpace(request.FaultCode))
            throw new ArgumentException("Не указан код неисправности.", nameof(request));
    }
}
