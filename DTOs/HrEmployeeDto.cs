namespace HRIntegrationPlatform.DTOs;

public class HrEmployeeDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public CompanyDto Company { get; set; } = new();
}

public class CompanyDto
{
    public string Department { get; set; } = string.Empty;
}

public class HrResponseDto
{
    public List<HrEmployeeDto> Users { get; set; } = new();
}
