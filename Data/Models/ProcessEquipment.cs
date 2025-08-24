namespace FacilityLeasing.Data.Models;

public class ProcessEquipment
{
    public Guid Code { get; set; }
    public string Name { get; set; } = null!;
    public double Area { get; set; }
    public IEnumerable<PlacementContract> PlacementContracts { get; set; } = null!;
    public ProcessEquipment()
    {
         Code = Guid.NewGuid();
    }
}
