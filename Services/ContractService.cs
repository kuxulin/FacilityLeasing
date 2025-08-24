using AutoMapper;
using FacilityLeasing.Data.Models;
using FacilityLeasing.Data.ViewModels;
using FacilityLeasing.Repositories.Interfaces;
using FacilityLeasing.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FacilityLeasing.Services;

public class ContractService(
    IContractRepository _contractRepository,
    IFacilityRepository _facilityRepository,
    IEquipmentRepository _equipmentRepository,
    IMapper _mapper
    ) :IContractService
{
    public async Task<bool> CreateContactAsync(ContractCreateViewModel viewModel)
    {
        var facility = await _facilityRepository.GetAll()
            .SingleAsync(f => f.Code == viewModel.FacilityCode);

        var equipment = await _equipmentRepository.GetAll()
            .SingleAsync(e => e.Code == viewModel.EquipmentCode);

        if (!IsContractValid(facility.Area, equipment.Area, viewModel.EquipmentsCount))
            return false;

        var contract = new PlacementContract()
        {
            Facility = facility,
            Equipment = equipment,
            EquipmentsCount = viewModel.EquipmentsCount
        };

        await _contractRepository.AddAsync(contract);
        return true;
    }

    private bool IsContractValid(double facilityArea, double equipmentArea, int equipmentCount)
    {
        return facilityArea >= equipmentArea * equipmentCount;
    }

    public async Task<IEnumerable<ContractReadViewModel>> GetAllContractsAsync()
    {
        var contracts = await _contractRepository.GetAll()
            .Include(c => c.Facility)
            .Include(c => c.Equipment)
            .ToListAsync();

        return _mapper.Map<IEnumerable<ContractReadViewModel>>(contracts);
    }
}
