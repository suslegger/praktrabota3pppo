using ItSupport.StateReport.Services;
using ItSupport.StateReport.States;

namespace ItSupport.StateReport.Domain;

/// <summary>
/// Конкретный автомат (Context в терминах паттерна «Состояние»).
/// Заявка хранит текущее состояние и делегирует все события ему.
/// </summary>
public sealed class SupportTicket
{
    public string Number { get; }
    public Workstation Workstation { get; }
    public string Employee { get; }
    public string Description { get; }
    public Location OperatorLocation { get; set; }

    /// <summary>Текущее состояние заявки.</summary>
    public ITicketState State { get; private set; }

    public List<string> History { get; } = new();
    public string Correspondence { get; private set; } = string.Empty;
    public string LlmDraft { get; private set; } = string.Empty;
    public string RouteInfo { get; private set; } = string.Empty;
    public string? Resolution { get; private set; }

    public string StateName => State.DisplayName;

    /// <summary>Строка для списка заявок в главной форме.</summary>
    public string DisplayText => $"{Number}  [{StateName}]  {Workstation.Id}";

    public SupportTicket(
        string number,
        Workstation workstation,
        string employee,
        string description,
        Location operatorLocation,
        ITicketState? initialState = null)
    {
        Number = number;
        Workstation = workstation;
        Employee = employee;
        Description = description;
        OperatorLocation = operatorLocation;
        State = initialState ?? new NewTicketState();
        Log($"Заявка создана. АРМ: {workstation.Id}. Исходное состояние: {StateName}.");
    }

    // ---- События: контекст не знает, как именно они обрабатываются ----

    public void Accept() => State.OnAccept(this);
    public void Reject(string reason) => State.OnReject(this, reason);
    public void SendMessage(string author, string text) => State.OnMessage(this, author, text);
    public void ProcessWithLlm(ILlmAssistant llm) => State.OnProcessWithLlm(this, llm);
    public void TryRemoteFix() => State.OnTryRemoteFix(this);
    public void RemoteFixSucceeded(string resolution) => State.OnRemoteFixSucceeded(this, resolution);
    public void RemoteFixFailed() => State.OnRemoteFixFailed(this);
    public void BuildRoute(IRoutePlanner planner) => State.OnBuildRoute(this, planner);
    public void CompleteOnSite(string resolution) => State.OnCompleteOnSite(this, resolution);

    // ---- Служебные операции, которыми пользуются конкретные состояния ----

    public void TransitionTo(ITicketState next, string reason)
    {
        Log($"{StateName} -> {next.DisplayName}: {reason}");
        State = next;
    }

    public void Log(string message) =>
        History.Add($"{DateTime.Now:HH:mm:ss}  {message}");

    public void DenyEvent(string eventName) =>
        Log($"Событие «{eventName}» невозможно в состоянии «{StateName}».");

    public void AddCorrespondence(string line) =>
        Correspondence += $"{DateTime.Now:HH:mm:ss}  {line}{Environment.NewLine}";

    public void SetLlmDraft(string draft)
    {
        LlmDraft = draft;
        Log("Большая языковая модель сформировала черновик ответа сотруднику.");
    }

    public void SetRouteInfo(string route)
    {
        RouteInfo = route;
        Log(route);
    }

    public void SetResolution(string resolution)
    {
        Resolution = resolution;
        Log($"Инцидент устранён: {resolution}");
    }
}
