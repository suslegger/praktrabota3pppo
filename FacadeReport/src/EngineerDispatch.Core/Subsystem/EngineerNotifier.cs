namespace ItSupport.EngineerDispatch.Core;

/// <summary>
/// Класс подсистемы: формирует уведомление инженеру о принятом решении.
/// </summary>
public sealed class EngineerNotifier
{
    public string Notify(string workstationId, EngineerTripPlan plan)
        => $"Инженер уведомлён об АРМ {workstationId}: {plan.Decision}.";
}
