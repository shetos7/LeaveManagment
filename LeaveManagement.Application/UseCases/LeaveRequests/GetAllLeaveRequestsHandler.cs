using LeaveManagement.Application.DTOs;
using LeaveManagement.Domain.Repositories;
using MediatR;

namespace LeaveManagement.Application.UseCases.LeaveRequests;

public class GetAllLeaveRequestsHandler : IRequestHandler<GetAllLeaveRequestsQuery, IEnumerable<LeaveRequestDto>>
{
    private readonly ILeaveRequestRepository _leaveRequestRepository;

    public GetAllLeaveRequestsHandler(ILeaveRequestRepository leaveRequestRepository)
    {
        _leaveRequestRepository = leaveRequestRepository;
    }

    public async Task<IEnumerable<LeaveRequestDto>> Handle(GetAllLeaveRequestsQuery request, CancellationToken cancellationToken)
    {
        var leaveRequests = await _leaveRequestRepository.GetAllAsync(cancellationToken);
        return leaveRequests.Select(MapToDto);
    }

    private static LeaveRequestDto MapToDto(Domain.Entities.LeaveRequest leaveRequest)
    {
        return new LeaveRequestDto
        {
            Id = leaveRequest.Id,
            EmployeeId = leaveRequest.EmployeeId,
            EmployeeName = $"{leaveRequest.Employee.FirstName} {leaveRequest.Employee.LastName}",
            LeaveTypeId = leaveRequest.LeaveTypeId,
            LeaveTypeName = leaveRequest.LeaveType.Name,
            StartDate = leaveRequest.StartDate,
            EndDate = leaveRequest.EndDate,
            Days = leaveRequest.Days,
            Reason = leaveRequest.Reason,
            Status = leaveRequest.Status,
            ApprovedBy = leaveRequest.ApprovedBy,
            ApproverName = leaveRequest.Approver != null ? $"{leaveRequest.Approver.FirstName} {leaveRequest.Approver.LastName}" : null,
            ApprovedAt = leaveRequest.ApprovedAt,
            RejectionReason = leaveRequest.RejectionReason,
            CancelledAt = leaveRequest.CancelledAt,
            CreatedAt = leaveRequest.CreatedAt
        };
    }
}

