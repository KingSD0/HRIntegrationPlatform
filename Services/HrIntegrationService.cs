using HRIntegrationPlatform.DTOs;
using HRIntegrationPlatform.Models;

namespace HRIntegrationPlatform.Services;

public class HrIntegrationService
{
    private readonly HttpClient _httpClient;

    public HrIntegrationService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Employee>> GetEmployeesAsync()
    {
        var response = await _httpClient
            .GetFromJsonAsync<HrResponseDto>(
                "https://dummyjson.com/users");

        if (response == null)
        {
            return new List<Employee>();
        }

        return response.Users.Select(user => new Employee
        {
            ExternalId = user.Id,
            FullName = $"{user.FirstName} {user.LastName}",
            Email = user.Email,
            Department = user.Company.Department
        }).ToList();
    }
}
