namespace ItSupport.StateReport.Domain;

/// <summary>
/// Местоположение АРМ или оператора системы. Значение сравнивается по содержимому,
/// что позволяет определить, совпадают ли места нахождения.
/// </summary>
public readonly record struct Location(string Building, string Room)
{
    public override string ToString() => $"{Building}, комн. {Room}";
}
