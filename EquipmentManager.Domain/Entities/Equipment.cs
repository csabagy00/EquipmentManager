using EquipmentManager.Domain.Enums;

namespace EquipmentManager.Domain.Entities;

public class Equipment
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string SerialNumber { get; set; } = "";
    public Status Status { get; set; }
}
