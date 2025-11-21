namespace LeaveManagement.Application.DTOs;

public class LeaveBalanceDto
{
    public Guid LeaveTypeId { get; set; }
    public string LeaveTypeName { get; set; } = string.Empty;
    public int Balance { get; set; }
    public int Year { get; set; }
    public int? CarriedForwardFromPreviousYear { get; set; }
}

