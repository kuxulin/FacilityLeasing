using FacilityLeasing.Data.ViewModels;

namespace FacilityLeasing.Services.Interfaces;

public interface IContractService
{
    Task<bool> CreateContactAsync(ContractCreateViewModel viewModel);
    Task<IEnumerable<ContractReadViewModel>> GetAllContractsAsync();
}
