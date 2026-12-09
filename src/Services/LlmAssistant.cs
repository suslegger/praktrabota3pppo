using ItSupport.StateReport.Domain;

namespace ItSupport.StateReport.Services;

/// <summary>
/// Локальная заглушка языковой модели. В реальной платформе реализация
/// обращается к внешнему LLM API, интерфейс при этом остаётся прежним.
/// </summary>
public sealed class LlmAssistant : ILlmAssistant
{
    public string ComposeReply(SupportTicket ticket) =>
        $"Здравствуйте, {ticket.Employee}! " +
        $"Мы получили вашу заявку {ticket.Number} по АРМ {ticket.Workstation.Id}: «{ticket.Description}». " +
        "Рекомендуем перезапустить прикладное программное обеспечение и проверить соединение с сетью. " +
        "Если проблема сохранится, оператор подключится к рабочему месту удалённо.";
}
