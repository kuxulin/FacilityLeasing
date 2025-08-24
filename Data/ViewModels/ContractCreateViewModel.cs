namespace FacilityLeasing.Data.ViewModels;

public class ContractCreateViewModel
{
    public Guid FacilityCode { get; set; }
    public Guid EquipmentCode { get; set; }
    public int EquipmentsCount { get; set; }
}
