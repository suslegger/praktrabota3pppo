namespace ItSupport.EngineerDispatch.Core;

/// <summary>Заявка на обработку неисправности АРМ.</summary>
public sealed record EngineerTripRequest(
    string IncidentId,
    string WorkstationId,
    string Address,
    string FaultCode);

/// <summary>Маршрут до неисправного АРМ, построенный подсистемой.</summary>
public sealed record RoutePlan(double DistanceKm, int TravelMinutes);

/// <summary>Решение фасада: удалённое устранение или выезд инженера.</summary>
public sealed record EngineerTripPlan(
    string IncidentId,
    string WorkstationId,
    string Address,
    string FaultCode,
    string Decision,
    double DistanceKm,
    int TravelMinutes,
    decimal Cost,
    string Notification)
{
    public override string ToString() =>
        $"{IncidentId,-10} | {WorkstationId,-9} | {FaultCode,-14} | {Address,-42} | " +
        $"{Decision,-22} | {DistanceKm,4:F1} км / {TravelMinutes,2} мин | {Cost,10:N2} руб.";
}
