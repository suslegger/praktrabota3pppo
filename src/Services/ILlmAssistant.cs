using ItSupport.StateReport.Domain;

namespace ItSupport.StateReport.Services;

/// <summary>
/// Подключённая большая языковая модель модуля технической поддержки.
/// </summary>
public interface ILlmAssistant
{
    string ComposeReply(SupportTicket ticket);
}
