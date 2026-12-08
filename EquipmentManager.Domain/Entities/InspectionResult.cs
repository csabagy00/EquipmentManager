namespace EquipmentManager.Domain.Entities;

public class InspectionResult   
{
    public int Id { get; set; }
    public int InspectionId { get; set; }
    public int ComponentId { get; set; }
    public bool Passed { get; set; }
    public string Notes { get; set; } = "";

    public Inspection Inspection { get; set; } = null!;
    public Component Component { get; set; } = null!;
}
