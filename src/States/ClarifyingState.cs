using ItSupport.StateReport.Domain;
using ItSupport.StateReport.Services;

namespace ItSupport.StateReport.States;

/// <summary>
/// Заявка принята, оператор уточняет проблему с сотрудником.
/// </summary>
public sealed class ClarifyingState : TicketStateBase
{
    public override string DisplayName => "Уточнение";

    public override void OnMessage(SupportTicket ticket, string author, string message) =>
        ticket.AddCorrespondence($"{author}: {message}");

    public override void OnProcessWithLlm(SupportTicket ticket, ILlmAssistant llm)
    {
        ticket.SetLlmDraft(llm.ComposeReply(ticket));
        ticket.TransitionTo(new LlmProcessedState(), "ответ сформирован языковой моделью");
    }

    public override void OnTryRemoteFix(SupportTicket ticket)
    {
        ticket.AddCorrespondence("Оператор: Подключаюсь к АРМ удалённо для диагностики.");
        ticket.TransitionTo(new RemoteFixState(), "открыто удалённое подключение к АРМ");
    }

    public override void OnReject(SupportTicket ticket, string reason)
    {
        ticket.AddCorrespondence($"Оператор: Заявка отклонена. Причина: {reason}");
        ticket.TransitionTo(new RejectedState(), $"оператор отклонил заявку ({reason})");
    }
}
