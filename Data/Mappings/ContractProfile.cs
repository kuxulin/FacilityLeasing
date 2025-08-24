using AutoMapper;
using FacilityLeasing.Data.Models;
using FacilityLeasing.Data.ViewModels;

namespace FacilityLeasing.Data.Mappings;

public class ContractProfile : Profile
{
    public ContractProfile()
    {
        CreateMap<PlacementContract, ContractReadViewModel>()
            .ForMember(vm => vm.FacilityName, config => config.MapFrom(c => c.Facility.Name))
            .ForMember(vm => vm.EquipmentName, config => config.MapFrom(c => c.Equipment.Name));
    }
}
