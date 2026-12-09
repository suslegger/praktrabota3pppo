using ItSupport.StateReport.Domain;

namespace ItSupport.StateReport.States;

/// <summary>Заявка отклонена, но общение с сотрудником ещё возможно.</summary>
public sealed class RejectedState : TicketStateBase
{
    public override string DisplayName => "Отклонена";

    public override void OnMessage(SupportTicket ticket, string author, string text) =>
        ticket.AddMessage($"{author}: {text}");
}
