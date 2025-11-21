namespace LeaveManagement.Application.DTOs;

public class ApproveLeaveRequestDto
{
    public bool IsApproved { get; set; }
    public string? RejectionReason { get; set; }
}

