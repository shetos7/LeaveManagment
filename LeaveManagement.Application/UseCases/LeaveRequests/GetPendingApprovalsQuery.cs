using LeaveManagement.Application.DTOs;
using MediatR;

namespace LeaveManagement.Application.UseCases.LeaveRequests;

public class GetPendingApprovalsQuery : IRequest<IEnumerable<LeaveRequestDto>>
{
    public Guid ManagerId { get; set; }
}

