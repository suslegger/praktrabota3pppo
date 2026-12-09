namespace ItSupport.EngineerDispatch.Core;

/// <summary>
/// Класс подсистемы: определяет, можно ли устранить неисправность удалённо.
/// Не знает о существовании фасада.
/// </summary>
public sealed class DiagnosticsService
{
    public bool CanFixRemotely(string faultCode) => faultCode.Trim().ToUpperInvariant() switch
    {
        "NETWORK" or "SOFTWARE" => true,
        _ => false
    };
}
