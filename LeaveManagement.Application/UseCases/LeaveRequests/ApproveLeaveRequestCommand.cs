using LeaveManagement.Application.DTOs;
using MediatR;

namespace LeaveManagement.Application.UseCases.LeaveRequests;

public class ApproveLeaveRequestCommand : IRequest<LeaveRequestDto>
{
    public Guid LeaveRequestId { get; set; }
    public Guid ManagerId { get; set; }
    public bool IsApproved { get; set; }
    public string? RejectionReason { get; set; }
}

