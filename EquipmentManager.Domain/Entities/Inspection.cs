using EquipmentManager.Domain.Enums;

namespace EquipmentManager.Domain.Entities;

public class Inspection
{
    public int Id { get; set; }
    public int EquipmentId { get; set; }
    public DateOnly InspectionDate { get; set; }
    public Result Result { get; set; }

    public Equipment Equipment { get; set; } = null!;
    public InspectionResult InspectionResult { get; set; } = null!;
}
