namespace LeaveManagement.Application.DTOs;

public class LeaveTypeDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int MaxDaysPerYear { get; set; }
    public bool RequiresApproval { get; set; }
    public bool IsActive { get; set; }
    public bool CanCarryForward { get; set; }
    public int? MinDaysAdvanceNotice { get; set; }
}

