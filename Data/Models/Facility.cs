namespace FacilityLeasing.Data.Models;

public class Facility
{
    public Guid Code { get; set; }
    public string Name { get; set; } = null!;
    public double Area { get; set; }
    public IEnumerable<PlacementContract> PlacementContracts { get; set; } = null!;

    public Facility()
    {
        Code = Guid.NewGuid();
    }
}
