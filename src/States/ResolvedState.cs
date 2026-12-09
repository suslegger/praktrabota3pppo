using ItSupport.StateReport.Domain;

namespace ItSupport.StateReport.States;

/// <summary>Конечное состояние.</summary>
public sealed class ResolvedState : TicketStateBase
{
    public override string DisplayName => "Закрыта";
}
