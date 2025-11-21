using LeaveManagement.Application.DTOs;
using MediatR;

namespace LeaveManagement.Application.UseCases.LeaveRequests;

public class CancelLeaveRequestCommand : IRequest<LeaveRequestDto>
{
    public Guid LeaveRequestId { get; set; }
    public Guid EmployeeId { get; set; }
}

