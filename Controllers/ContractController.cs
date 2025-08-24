using FacilityLeasing.Data.ViewModels;
using FacilityLeasing.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FacilityLeasing.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize]
public class ContractController(IContractService _service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllContractsAsync()
    {
        return Ok(await _service.GetAllContractsAsync());
    }

    [HttpPost]
    public async Task<IActionResult> CreateContractAsync(ContractCreateViewModel viewModel)
    {
        var result = await _service.CreateContactAsync(viewModel);
        return result ? Ok() : BadRequest();
    }
}

