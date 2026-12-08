using EquipmentManager.Domain.Enums;

namespace EquipmentManager.Domain.Entities;

public class MaintenanceTask
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public Priority Priority { get; set; }
    public Status Status { get; set; }

    public int EquipmentId { get; set; }
    public int TechnicianId { get; set; }

    public Equipment Equipment { get; set; } = null!;
    public Technician Technician { get; set; } = null!;
}
