using EquipmentManager.Domain.Enums;

namespace EquipmentManager.Domain.Entities;

public class Component
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int EquipmentId { get; set; }
    public Status Status { get; set; }

    public Equipment Equipment { get; set; } = null!;
}
