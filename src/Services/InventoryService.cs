using ItSupport.StateReport.Domain;

namespace ItSupport.StateReport.Services;

/// <summary>
/// Модуль инвентаризации: добавление, изменение и удаление оборудования.
/// </summary>
public sealed class InventoryService
{
    private readonly List<Workstation> _items;

    public InventoryService(IEnumerable<Workstation> seed) => _items = new List<Workstation>(seed);

    public IReadOnlyList<Workstation> GetAll() => _items.AsReadOnly();

    public Workstation? Find(string id) =>
        _items.FirstOrDefault(item => item.Id == id);

    public bool Add(Workstation workstation)
    {
        if (Find(workstation.Id) is not null)
        {
            return false;
        }

        _items.Add(workstation);
        return true;
    }

    public bool Update(string id, string model, Location location, string employee)
    {
        var workstation = Find(id);
        if (workstation is null)
        {
            return false;
        }

        // Изменяем тот же экземпляр: уже созданные заявки видят актуальные данные.
        workstation.Model = model;
        workstation.Location = location;
        workstation.Employee = employee;
        return true;
    }

    public bool Delete(string id)
    {
        var workstation = Find(id);
        return workstation is not null && _items.Remove(workstation);
    }
}
