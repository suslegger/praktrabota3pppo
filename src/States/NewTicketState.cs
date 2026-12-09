using ItSupport.StateReport.Domain;
using ItSupport.StateReport.Services;

namespace ItSupport.StateReport.States;

/// <summary>
/// Заявка только что оставлена сотрудником.
/// </summary>
public sealed class NewTicketState : TicketStateBase
{
    public override string DisplayName => "Новая";

    public override void OnAccept(SupportTicket ticket)
    {
        ticket.AddCorrespondence("Оператор: Заявка принята. Опишите, пожалуйста, проблему подробнее.");
        ticket.TransitionTo(new ClarifyingState(), "оператор принял заявку");
    }

    public override void OnReject(SupportTicket ticket, string reason)
    {
        ticket.AddCorrespondence($"Оператор: Заявка отклонена. Причина: {reason}");
        ticket.TransitionTo(new RejectedState(), $"оператор отклонил заявку ({reason})");
    }

    public override void OnMessage(SupportTicket ticket, string author, string message) =>
        ticket.AddCorrespondence($"{author}: {message}");

    public override void OnProcessWithLlm(SupportTicket ticket, ILlmAssistant llm)
    {
        ticket.SetLlmDraft(llm.ComposeReply(ticket));
        ticket.TransitionTo(new LlmProcessedState(), "сформирован черновик ответа языковой моделью");
    }
}
