namespace LeaveManagement.Application.DTOs;

public class UpdateEmployeeDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public Guid? ManagerId { get; set; }
    public bool? IsManager { get; set; }
    public bool? IsHR { get; set; }
    public bool? IsActive { get; set; }
}

