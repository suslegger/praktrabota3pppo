using ItSupport.StateReport.Domain;
using ItSupport.StateReport.Services;

namespace ItSupport.StateReport.States;

/// <summary>
/// Оператор подключён к АРМ удалённо и пытается устранить неисправность.
/// </summary>
public sealed class RemoteFixState : TicketStateBase
{
    public override string DisplayName => "Удалённое устранение";

    public override void OnMessage(SupportTicket ticket, string author, string message) =>
        ticket.AddCorrespondence($"{author}: {message}");

    public override void OnRemoteFixSucceeded(SupportTicket ticket, string resolution)
    {
        ticket.AddCorrespondence($"Оператор: Неисправность устранена удалённо. {resolution}");
        ticket.SetResolution(resolution);
        ticket.TransitionTo(new ResolvedState(), "неисправность устранена удалённо");
    }

    public override void OnRemoteFixFailed(SupportTicket ticket)
    {
        ticket.AddCorrespondence(
            "Оператор: Удалённо устранить неисправность не удалось. " +
            $"Местоположение АРМ: {ticket.Workstation.Location}.");

        if (ticket.Workstation.Location == ticket.OperatorLocation)
        {
            ticket.SetRouteInfo("АРМ и оператор находятся в одном месте — маршрут не требуется.");
            ticket.TransitionTo(new OnSiteState(), "требуется выезд, маршрут не нужен");
        }
        else
        {
            ticket.Log($"Местоположение оператора: {ticket.OperatorLocation}. Места не совпадают.");
            ticket.TransitionTo(new RouteState(), "требуется выезд, нужно построить маршрут");
        }
    }
}
