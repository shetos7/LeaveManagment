namespace LeaveManagement.Application.DTOs;

public class CreateEmployeeDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public Guid? ManagerId { get; set; }
    public bool IsManager { get; set; }
    public bool IsHR { get; set; }
}

