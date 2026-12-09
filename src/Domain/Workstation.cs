namespace ItSupport.StateReport.Domain;

/// <summary>
/// Автоматизированное рабочее место из модуля инвентаризации.
/// </summary>
public sealed class Workstation
{
    public string Id { get; }
    public string Model { get; set; }
    public Location Location { get; set; }
    public string Employee { get; set; }

    public Workstation(string id, string model, Location location, string employee)
    {
        Id = id;
        Model = model;
        Location = location;
        Employee = employee;
    }

    public override string ToString() => $"{Id} — {Model} ({Location})";
}
