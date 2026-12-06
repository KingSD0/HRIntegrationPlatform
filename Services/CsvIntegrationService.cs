using System.Globalization;
using CsvHelper;
using HRIntegrationPlatform.DTOs;
using HRIntegrationPlatform.Models;

namespace HRIntegrationPlatform.Services;

public class CsvIntegrationService
{
    private readonly IWebHostEnvironment _environment;

    public CsvIntegrationService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public List<Employee> GetEmployees()
    {
        var path = Path.Combine(
            _environment.ContentRootPath,
            "Data",
            "employees.csv");

        using var csv = CsvReader.FromFile(path);

        return csv.GetRecords<CsvEmployeeDto>()
            .Select(employee => new Employee
            {
                ExternalId = employee.Id,
                FullName = $"{employee.FirstName} {employee.LastName}",
                Email = employee.Email,
                Department = employee.Department
            }).ToList();
    }
}
