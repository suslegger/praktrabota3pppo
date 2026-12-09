using ItSupport.StateReport.Domain;

namespace ItSupport.StateReport.States;

/// <summary>
/// Конечное состояние: заявка закрыта, новые события недопустимы.
/// </summary>
public sealed class ResolvedState : TicketStateBase
{
    public override string DisplayName => "Закрыта";
}
