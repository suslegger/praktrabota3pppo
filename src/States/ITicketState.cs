using ItSupport.StateReport.Domain;

namespace ItSupport.StateReport.States;

/// <summary>Состояние: объявляет обработку событий автомата.</summary>
public interface ITicketState
{
    string DisplayName { get; }

    void OnAccept(SupportTicket ticket);
    void OnReject(SupportTicket ticket, string reason);
    void OnMessage(SupportTicket ticket, string author, string text);
    void OnProcessWithLlm(SupportTicket ticket);
    void OnRemoteFixed(SupportTicket ticket, string resolution);
    void OnRemoteFailed(SupportTicket ticket);
    void OnClose(SupportTicket ticket, string resolution);
}
