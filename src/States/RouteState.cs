using ItSupport.StateReport.Domain;
using ItSupport.StateReport.Services;

namespace ItSupport.StateReport.States;

/// <summary>
/// Удалённое устранение невозможно, местоположения не совпадают —
/// системе предлагается построить маршрут до АРМ.
/// </summary>
public sealed class RouteState : TicketStateBase
{
    public override string DisplayName => "Построение маршрута";

    public override void OnMessage(SupportTicket ticket, string author, string message) =>
        ticket.AddCorrespondence($"{author}: {message}");

    public override void OnBuildRoute(SupportTicket ticket, IRoutePlanner planner)
    {
        var route = planner.BuildRoute(ticket.OperatorLocation, ticket.Workstation.Location);
        ticket.SetRouteInfo(route);
        ticket.AddCorrespondence($"Оператор: {route}");
        ticket.TransitionTo(new OnSiteState(), "маршрут построен, оператор выезжает");
    }
}
