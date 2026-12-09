using ItSupport.StateReport.Domain;

namespace ItSupport.StateReport.States;

/// <summary>Выезд к АРМ (маршрут уже показан при необходимости).</summary>
public sealed class OnSiteState : TicketStateBase
{
    public override string DisplayName => "Выезд";

    public override void OnMessage(SupportTicket ticket, string author, string text) =>
        ticket.AddMessage($"{author}: {text}");

    public override void OnClose(SupportTicket ticket, string resolution)
    {
        ticket.AddMessage($"Оператор: Устранено при выезде. {resolution}");
        ticket.SetResolution(resolution);
        ticket.TransitionTo(new ResolvedState(), "неисправность устранена на месте");
    }
}
