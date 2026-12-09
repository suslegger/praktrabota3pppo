using ItSupport.StateReport.Domain;
using ItSupport.StateReport.Services;

namespace ItSupport.StateReport.States;

/// <summary>
/// Черновик ответа подготовлен языковой моделью. Оператор может принять заявку,
/// отказаться, уточнить детали или сразу перейти к удалённому подключению.
/// </summary>
public sealed class LlmProcessedState : TicketStateBase
{
    public override string DisplayName => "Обработано LLM";

    public override void OnAccept(SupportTicket ticket)
    {
        ticket.AddCorrespondence("Оператор: Ответ языковой модели отправлен сотруднику. Заявка в работе.");
        ticket.TransitionTo(new ClarifyingState(), "оператор принял заявку после обработки LLM");
    }

    public override void OnReject(SupportTicket ticket, string reason)
    {
        ticket.AddCorrespondence($"Оператор: Заявка отклонена. Причина: {reason}");
        ticket.TransitionTo(new RejectedState(), $"оператор отклонил заявку ({reason})");
    }

    public override void OnMessage(SupportTicket ticket, string author, string message) =>
        ticket.AddCorrespondence($"{author}: {message}");

    public override void OnProcessWithLlm(SupportTicket ticket, ILlmAssistant llm) =>
        ticket.SetLlmDraft(llm.ComposeReply(ticket));

    public override void OnTryRemoteFix(SupportTicket ticket)
    {
        ticket.AddCorrespondence("Оператор: Подключаюсь к АРМ удалённо.");
        ticket.TransitionTo(new RemoteFixState(), "открыто удалённое подключение к АРМ");
    }
}
