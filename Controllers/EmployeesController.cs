using Microsoft.AspNetCore.Mvc;
using HRIntegrationPlatform.Services;

namespace HRIntegrationPlatform.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly HrIntegrationService _service;
    private readonly CsvIntegrationService _csvService;

    public EmployeesController(
        HrIntegrationService service,
        CsvIntegrationService csvService)
    {
        _service = service;
        _csvService = csvService;
    }

    [HttpGet]
    public async Task<IActionResult> GetEmployees()
    {
        var employees = await _service.GetEmployeesAsync();

        return Ok(employees);
    }

    [HttpGet("csv")]
    public IActionResult GetCsvEmployees()
    {
        var employees = _csvService.GetEmployees();

        return Ok(employees);
    }
}
