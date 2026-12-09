using ItSupport.StateReport.Domain;

namespace ItSupport.StateReport.States;

/// <summary>Новая заявка сотрудника.</summary>
public sealed class NewTicketState : TicketStateBase
{
    public override string DisplayName => "Новая";

    public override void OnAccept(SupportTicket ticket)
    {
        ticket.AddMessage("Оператор: Заявка принята. Подключаюсь к АРМ удалённо.");
        ticket.TransitionTo(new RemoteFixState(), "оператор принял заявку");
    }

    public override void OnReject(SupportTicket ticket, string reason)
    {
        ticket.AddMessage($"Оператор: Отказ. Причина: {reason}");
        ticket.TransitionTo(new RejectedState(), $"отказ ({reason})");
    }

    public override void OnMessage(SupportTicket ticket, string author, string text) =>
        ticket.AddMessage($"{author}: {text}");

    public override void OnProcessWithLlm(SupportTicket ticket) => ticket.SetLlmReply();
}
