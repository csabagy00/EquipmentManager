using EquipmentManager.Domain.Enums;

namespace EquipmentManager.Domain.Entities;

public class Equipment(string name, string serialNumber, Status status)
{
    public int Id { get; set; }
    public string Name { get; set; } = name;
    public string SerialNumber { get; set; } = serialNumber;
    public Status Status { get; set; } = status;
}
