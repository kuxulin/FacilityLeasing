namespace FacilityLeasing.Data.ViewModels;

public class ContractReadViewModel
{
    public int Id { get; set; }
    public string FacilityName { get; set; } = null!;
    public string EquipmentName { get; set; } = null!;
    public int EquipmentsCount { get; set; }
}

