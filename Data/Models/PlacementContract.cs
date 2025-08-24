namespace FacilityLeasing.Data.Models;

public class PlacementContract 
{
    public int Id { get; set; }
    public Guid FacilityCode { get; set; }
    public Facility Facility { get; set; } = null!;
    public Guid EquipmentCode { get; set; }
    public ProcessEquipment Equipment { get; set; } = null!;
    public int EquipmentsCount { get; set; }
}
