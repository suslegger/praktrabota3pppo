using ItSupport.StateReport.Domain;
using ItSupport.StateReport.Services;

namespace ItSupport.StateReport.States;

/// <summary>
/// Базовое состояние: события, которые в нём недопустимы, только фиксируются
/// в истории. Конкретные состояния переопределяют нужные события.
/// </summary>
public abstract class TicketStateBase : ITicketState
{
    public abstract string DisplayName { get; }

    protected static void Deny(SupportTicket ticket, string eventName) =>
        ticket.DenyEvent(eventName);

    public virtual void OnAccept(SupportTicket ticket) => Deny(ticket, "принять заявку");

    public virtual void OnReject(SupportTicket ticket, string reason) =>
        Deny(ticket, "отказаться от заявки");

    public virtual void OnMessage(SupportTicket ticket, string author, string message) =>
        Deny(ticket, "отправить сообщение");

    public virtual void OnProcessWithLlm(SupportTicket ticket, ILlmAssistant llm) =>
        Deny(ticket, "обработать заявку LLM");

    public virtual void OnTryRemoteFix(SupportTicket ticket) =>
        Deny(ticket, "удалённое подключение");

    public virtual void OnRemoteFixSucceeded(SupportTicket ticket, string resolution) =>
        Deny(ticket, "удалённое устранение");

    public virtual void OnRemoteFixFailed(SupportTicket ticket) =>
        Deny(ticket, "сообщить о неудаче удалённого устранения");

    public virtual void OnBuildRoute(SupportTicket ticket, IRoutePlanner planner) =>
        Deny(ticket, "построить маршрут");

    public virtual void OnCompleteOnSite(SupportTicket ticket, string resolution) =>
        Deny(ticket, "закрыть заявку после выезда");
}
