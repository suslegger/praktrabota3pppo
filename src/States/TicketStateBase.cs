using ItSupport.StateReport.Domain;

namespace ItSupport.StateReport.States;

/// <summary>Базовое состояние: недопустимые события только фиксируются в истории.</summary>
public abstract class TicketStateBase : ITicketState
{
    public abstract string DisplayName { get; }

    protected void Deny(SupportTicket ticket, string name) => ticket.Deny(name);

    public virtual void OnAccept(SupportTicket ticket) => Deny(ticket, "принять");
    public virtual void OnReject(SupportTicket ticket, string reason) => Deny(ticket, "отказать");
    public virtual void OnMessage(SupportTicket ticket, string author, string text) => Deny(ticket, "сообщение");
    public virtual void OnProcessWithLlm(SupportTicket ticket) => Deny(ticket, "обработка LLM");
    public virtual void OnRemoteFixed(SupportTicket ticket, string resolution) => Deny(ticket, "удаленное устранение");
    public virtual void OnRemoteFailed(SupportTicket ticket) => Deny(ticket, "не удалось удаленно");
    public virtual void OnClose(SupportTicket ticket, string resolution) => Deny(ticket, "закрыть заявку");
}
