using Microsoft.AspNetCore.Mvc;
using HRIntegrationPlatform.Services;

namespace HRIntegrationPlatform.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly HrIntegrationService _service;

    public EmployeesController(HrIntegrationService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetEmployees()
    {
        var employees = await _service.GetEmployeesAsync();

        return Ok(employees);
    }
}
