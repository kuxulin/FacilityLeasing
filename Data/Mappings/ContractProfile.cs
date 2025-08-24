using AutoMapper;
using FacilityLeasing.Data.Models;
using FacilityLeasing.Data.ViewModels;

namespace FacilityLeasing.Data.Mappings;

public class ContractProfile : Profile
{
    public ContractProfile()
    {
        CreateMap<PlacementContract, ContractReadViewModel>()
            .ForMember(vm => vm.FacilityCode, config => config.MapFrom(c => c.Facility.Code))
            .ForMember(vm => vm.EquipmentCode, config => config.MapFrom(c => c.Equipment.Code));
    }
}
