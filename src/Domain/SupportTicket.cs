using ItSupport.StateReport.States;

namespace ItSupport.StateReport.Domain;

/// <summary>
/// Конкретный автомат (Context): заявка техподдержки.
/// Само состояние решает, можно ли выполнить событие.
/// </summary>
public sealed class SupportTicket
{
    public string Number { get; }
    public Workstation Workstation { get; }
    public string Employee { get; }
    public string Description { get; }
    public string OperatorBuilding { get; set; }
    public string OperatorRoom { get; set; }
    public ITicketState State { get; private set; }

    public List<string> History { get; } = new();
    public string Correspondence { get; private set; } = string.Empty;
    public string LlmReply { get; private set; } = string.Empty;
    public string RouteInfo { get; private set; } = string.Empty;
    public string? Resolution { get; private set; }

    public string StateName => State.DisplayName;
    public string DisplayText => $"{Number} [{StateName}] {Workstation.Id}";

    public SupportTicket(string number, Workstation workstation, string employee,
        string description, string operatorBuilding, string operatorRoom)
    {
        Number = number;
        Workstation = workstation;
        Employee = employee;
        Description = description;
        OperatorBuilding = operatorBuilding;
        OperatorRoom = operatorRoom;
        State = new NewTicketState();
        Log($"Заявка создана. АРМ: {workstation.Id}, состояние: {StateName}");
    }

    // ---- события ----
    public void Accept() => State.OnAccept(this);
    public void Reject(string reason) => State.OnReject(this, reason);
    public void Message(string author, string text) => State.OnMessage(this, author, text);
    public void ProcessWithLlm() => State.OnProcessWithLlm(this);
    public void RemoteFixed(string text) => State.OnRemoteFixed(this, text);
    public void RemoteFailed() => State.OnRemoteFailed(this);
    public void Close(string text) => State.OnClose(this, text);

    // ---- служебные методы для состояний ----
    public void TransitionTo(ITicketState next, string reason)
    {
        Log($"{StateName} -> {next.DisplayName}: {reason}");
        State = next;
    }

    public void Deny(string eventName) =>
        Log($"Событие «{eventName}» недоступно в состоянии «{StateName}»");

    public void Log(string text) => History.Add($"{DateTime.Now:HH:mm:ss}  {text}");

    public void AddMessage(string line) =>
        Correspondence += $"{DateTime.Now:HH:mm:ss}  {line}{Environment.NewLine}";

    public void SetResolution(string text)
    {
        Resolution = text;
        Log($"Инцидент устранён: {text}");
    }

    public void SetLlmReply()
    {
        LlmReply = $"Здравствуйте, {Employee}! По заявке {Number} «{Description}» " +
                   "рекомендуем перезапустить ПО и проверить сеть. " +
                   "Если проблема останется, инженер подключится удалённо.";
        Log("Сформирован черновик ответа языковой моделью.");
    }

    /// <summary>Удалённое устранение не удалось: показать адрес и, если нужно, построить маршрут.</summary>
    public void PrepareVisit()
    {
        Log($"Местоположение АРМ: {Workstation.LocationText}; оператор: {OperatorBuilding}, комн. {OperatorRoom}");
        RouteInfo = Workstation.SameLocation(OperatorBuilding, OperatorRoom)
            ? "Местоположения совпадают — маршрут не требуется."
            : $"Маршрут: {OperatorBuilding}, комн. {OperatorRoom} -> " +
              $"{Workstation.LocationText}. Расстояние 6 км, 18 мин.";
        Log(RouteInfo);
        TransitionTo(new OnSiteState(), "удалённое устранение невозможно, требуется выезд");
    }
}
