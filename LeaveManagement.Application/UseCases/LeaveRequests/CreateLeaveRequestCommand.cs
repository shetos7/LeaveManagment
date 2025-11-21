using LeaveManagement.Application.DTOs;
using MediatR;

namespace LeaveManagement.Application.UseCases.LeaveRequests;

public class CreateLeaveRequestCommand : IRequest<LeaveRequestDto>
{
    public Guid EmployeeId { get; set; }
    public CreateLeaveRequestDto LeaveRequest { get; set; } = null!;
}

