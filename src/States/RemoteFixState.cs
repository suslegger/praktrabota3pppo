using ItSupport.StateReport.Domain;

namespace ItSupport.StateReport.States;

/// <summary>Оператор подключён к АРМ удалённо.</summary>
public sealed class RemoteFixState : TicketStateBase
{
    public override string DisplayName => "Удалённое устранение";

    public override void OnMessage(SupportTicket ticket, string author, string text) =>
        ticket.AddMessage($"{author}: {text}");

    public override void OnProcessWithLlm(SupportTicket ticket) => ticket.SetLlmReply();

    public override void OnRemoteFixed(SupportTicket ticket, string resolution)
    {
        ticket.AddMessage($"Оператор: Устранено удалённо. {resolution}");
        ticket.SetResolution(resolution);
        ticket.TransitionTo(new ResolvedState(), "неисправность устранена удалённо");
    }

    public override void OnRemoteFailed(SupportTicket ticket)
    {
        ticket.AddMessage($"Оператор: Удалённо устранить не удалось. АРМ: {ticket.Workstation.LocationText}");
        ticket.PrepareVisit();
    }
}
