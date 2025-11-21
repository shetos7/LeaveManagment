using LeaveManagement.Application.DTOs;
using LeaveManagement.Domain.Repositories;
using MediatR;

namespace LeaveManagement.Application.UseCases.LeaveRequests;

public class GetPendingApprovalsHandler : IRequestHandler<GetPendingApprovalsQuery, IEnumerable<LeaveRequestDto>>
{
    private readonly ILeaveRequestRepository _leaveRequestRepository;
    private readonly IEmployeeRepository _employeeRepository;

    public GetPendingApprovalsHandler(
        ILeaveRequestRepository leaveRequestRepository,
        IEmployeeRepository employeeRepository)
    {
        _leaveRequestRepository = leaveRequestRepository;
        _employeeRepository = employeeRepository;
    }

    public async Task<IEnumerable<LeaveRequestDto>> Handle(GetPendingApprovalsQuery request, CancellationToken cancellationToken)
    {
        var pendingLeaves = await _leaveRequestRepository.GetPendingByManagerIdAsync(request.ManagerId, cancellationToken);
        var result = new List<LeaveRequestDto>();

        foreach (var leave in pendingLeaves)
        {
            var employee = await _employeeRepository.GetByIdAsync(leave.EmployeeId, cancellationToken);
            if (employee != null)
            {
                result.Add(MapToDto(leave, employee, leave.LeaveType));
            }
        }

        return result;
    }

    private static LeaveRequestDto MapToDto(LeaveManagement.Domain.Entities.LeaveRequest leaveRequest,
        LeaveManagement.Domain.Entities.Employee employee, LeaveManagement.Domain.Entities.LeaveType leaveType)
    {
        return new LeaveRequestDto
        {
            Id = leaveRequest.Id,
            EmployeeId = leaveRequest.EmployeeId,
            EmployeeName = $"{employee.FirstName} {employee.LastName}",
            LeaveTypeId = leaveRequest.LeaveTypeId,
            LeaveTypeName = leaveType.Name,
            StartDate = leaveRequest.StartDate,
            EndDate = leaveRequest.EndDate,
            Days = leaveRequest.Days,
            Reason = leaveRequest.Reason,
            Status = leaveRequest.Status,
            ApprovedBy = leaveRequest.ApprovedBy,
            ApprovedAt = leaveRequest.ApprovedAt,
            RejectionReason = leaveRequest.RejectionReason,
            CancelledAt = leaveRequest.CancelledAt,
            CreatedAt = leaveRequest.CreatedAt
        };
    }
}

