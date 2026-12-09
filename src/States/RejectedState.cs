using ItSupport.StateReport.Domain;

namespace ItSupport.StateReport.States;

/// <summary>
/// Оператор отказался от заявки. Общение с сотрудником ещё возможно —
/// это позволяет уточнить причину отказа.
/// </summary>
public sealed class RejectedState : TicketStateBase
{
    public override string DisplayName => "Отклонена";

    public override void OnMessage(SupportTicket ticket, string author, string message) =>
        ticket.AddCorrespondence($"{author}: {message}");
}
