namespace FacilityLeasing.Data.ViewModels;

public class ContractReadViewModel
{
    public int Id { get; set; }
    public Guid FacilityCode { get; set; }
    public Guid EquipmentCode { get; set; }
    public int EquipmentsCount { get; set; }
}

