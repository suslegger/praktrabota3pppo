namespace ItSupport.StateReport.Domain;

/// <summary>
/// Автоматизированное рабочее место из модуля инвентаризации.
/// Местоположение хранится прямо в карточке — отдельного класса нет.
/// </summary>
public sealed class Workstation
{
    public string Id { get; }
    public string Model { get; set; }
    public string Building { get; set; }
    public string Room { get; set; }
    public string Employee { get; set; }

    public Workstation(string id, string model, string building, string room, string employee)
    {
        Id = id;
        Model = model;
        Building = building;
        Room = room;
        Employee = employee;
    }

    /// <summary>Текст для вывода местоположения.</summary>
    public string LocationText => $"{Building}, комн. {Room}";

    public bool SameLocation(string building, string room) =>
        Building == building && Room == room;

    public override string ToString() => $"{Id} — {Model} ({LocationText})";
}
