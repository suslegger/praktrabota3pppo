using ItSupport.StateReport.Domain;
using ItSupport.StateReport.Services;

namespace ItSupport.StateReport.States;

/// <summary>
/// Состояние (State): объявляет обработку всех событий автомата.
/// </summary>
public interface ITicketState
{
    string DisplayName { get; }

    void OnAccept(SupportTicket ticket);
    void OnReject(SupportTicket ticket, string reason);
    void OnMessage(SupportTicket ticket, string author, string message);
    void OnProcessWithLlm(SupportTicket ticket, ILlmAssistant llm);
    void OnTryRemoteFix(SupportTicket ticket);
    void OnRemoteFixSucceeded(SupportTicket ticket, string resolution);
    void OnRemoteFixFailed(SupportTicket ticket);
    void OnBuildRoute(SupportTicket ticket, IRoutePlanner planner);
    void OnCompleteOnSite(SupportTicket ticket, string resolution);
}
