using ItSupport.StateReport.Domain;
using ItSupport.StateReport.Services;

namespace ItSupport.StateReport.States;

/// <summary>
/// Оператор выезжает к АРМ и устраняет неисправность на месте.
/// </summary>
public sealed class OnSiteState : TicketStateBase
{
    public override string DisplayName => "Выезд";

    public override void OnMessage(SupportTicket ticket, string author, string message) =>
        ticket.AddCorrespondence($"{author}: {message}");

    public override void OnCompleteOnSite(SupportTicket ticket, string resolution)
    {
        ticket.AddCorrespondence($"Оператор: Неисправность устранена при выезде. {resolution}");
        ticket.SetResolution(resolution);
        ticket.TransitionTo(new ResolvedState(), "неисправность устранена на месте");
    }
}
