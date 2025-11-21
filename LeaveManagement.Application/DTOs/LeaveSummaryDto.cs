namespace LeaveManagement.Application.DTOs;

public class LeaveSummaryDto
{
    public IEnumerable<LeaveRequestDto> PastLeaves { get; set; } = new List<LeaveRequestDto>();
    public IEnumerable<LeaveRequestDto> PendingLeaves { get; set; } = new List<LeaveRequestDto>();
    public IEnumerable<LeaveRequestDto> UpcomingApprovedLeaves { get; set; } = new List<LeaveRequestDto>();
    public IEnumerable<LeaveBalanceDto> LeaveBalances { get; set; } = new List<LeaveBalanceDto>();
}

