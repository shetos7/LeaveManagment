using LeaveManagement.Application.DTOs;
using LeaveManagement.Domain.Repositories;
using LeaveManagement.Domain.ValueObjects;
using MediatR;

namespace LeaveManagement.Application.UseCases.LeaveRequests;

public class GetLeaveSummaryHandler : IRequestHandler<GetLeaveSummaryQuery, LeaveSummaryDto>
{
    private readonly ILeaveRequestRepository _leaveRequestRepository;
    private readonly ILeaveBalanceRepository _leaveBalanceRepository;
    private readonly IEmployeeRepository _employeeRepository;

    public GetLeaveSummaryHandler(
        ILeaveRequestRepository leaveRequestRepository,
        ILeaveBalanceRepository leaveBalanceRepository,
        IEmployeeRepository employeeRepository)
    {
        _leaveRequestRepository = leaveRequestRepository;
        _leaveBalanceRepository = leaveBalanceRepository;
        _employeeRepository = employeeRepository;
    }

    public async Task<LeaveSummaryDto> Handle(GetLeaveSummaryQuery request, CancellationToken cancellationToken)
    {
        var allLeaves = (await _leaveRequestRepository.GetByEmployeeIdAsync(request.EmployeeId, cancellationToken)).ToList();
        var balances = await _leaveBalanceRepository.GetByEmployeeIdAsync(request.EmployeeId, request.Year, cancellationToken);
        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId, cancellationToken);

        var now = DateTime.UtcNow.Date;

        var pastLeaves = allLeaves
            .Where(l => l.Status == LeaveStatus.Approved && l.EndDate < now)
            .Select(l => MapToDto(l, employee!, l.LeaveType))
            .ToList();

        var pendingLeaves = allLeaves
            .Where(l => l.Status == LeaveStatus.Pending)
            .Select(l => MapToDto(l, employee!, l.LeaveType))
            .ToList();

        var upcomingApprovedLeaves = allLeaves
            .Where(l => l.Status == LeaveStatus.Approved && l.StartDate >= now)
            .Select(l => MapToDto(l, employee!, l.LeaveType))
            .ToList();

        var leaveBalances = balances.Select(b => new LeaveBalanceDto
        {
            LeaveTypeId = b.LeaveTypeId,
            LeaveTypeName = b.LeaveType.Name,
            Balance = b.Balance,
            Year = b.Year,
            CarriedForwardFromPreviousYear = b.CarriedForwardFromPreviousYear
        }).ToList();

        return new LeaveSummaryDto
        {
            PastLeaves = pastLeaves,
            PendingLeaves = pendingLeaves,
            UpcomingApprovedLeaves = upcomingApprovedLeaves,
            LeaveBalances = leaveBalances
        };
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

