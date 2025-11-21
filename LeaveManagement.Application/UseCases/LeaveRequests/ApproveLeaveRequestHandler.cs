using LeaveManagement.Application.DTOs;
using LeaveManagement.Application.Interfaces;
using LeaveManagement.Domain.Repositories;
using MediatR;

namespace LeaveManagement.Application.UseCases.LeaveRequests;

public class ApproveLeaveRequestHandler : IRequestHandler<ApproveLeaveRequestCommand, LeaveRequestDto>
{
    private readonly ILeaveRequestRepository _leaveRequestRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly ILeaveBalanceRepository _leaveBalanceRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly INotificationService _notificationService;

    public ApproveLeaveRequestHandler(
        ILeaveRequestRepository leaveRequestRepository,
        IEmployeeRepository employeeRepository,
        ILeaveBalanceRepository leaveBalanceRepository,
        IUnitOfWork unitOfWork,
        INotificationService notificationService)
    {
        _leaveRequestRepository = leaveRequestRepository;
        _employeeRepository = employeeRepository;
        _leaveBalanceRepository = leaveBalanceRepository;
        _unitOfWork = unitOfWork;
        _notificationService = notificationService;
    }

    public async Task<LeaveRequestDto> Handle(ApproveLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        var leaveRequest = await _leaveRequestRepository.GetByIdAsync(request.LeaveRequestId, cancellationToken);
        if (leaveRequest == null)
            throw new InvalidOperationException("Leave request not found");

        var approver = await _employeeRepository.GetByIdAsync(request.ManagerId, cancellationToken);
        if (approver == null)
            throw new InvalidOperationException("Approver not found");

        // Verify approver is either a manager or HR
        if (!approver.IsManager && !approver.IsHR)
            throw new InvalidOperationException("Only managers or HR can approve leave requests");

        var employee = await _employeeRepository.GetByIdAsync(leaveRequest.EmployeeId, cancellationToken);
        if (employee == null)
            throw new InvalidOperationException("Employee not found");

        // If not HR, verify manager is the employee's manager
        if (!approver.IsHR && employee.ManagerId != request.ManagerId)
            throw new UnauthorizedAccessException("You are not authorized to approve this leave request");

        if (request.IsApproved)
        {
            leaveRequest.Approve(request.ManagerId);

            // Deduct balance
            var year = leaveRequest.StartDate.Year;
            var balance = await _leaveBalanceRepository.GetByEmployeeAndLeaveTypeAsync(
                leaveRequest.EmployeeId, leaveRequest.LeaveTypeId, year, cancellationToken);
            if (balance != null)
            {
                balance.Deduct(leaveRequest.Days);
                await _leaveBalanceRepository.UpdateAsync(balance, cancellationToken);
            }
        }
        else
        {
            leaveRequest.Reject(request.ManagerId, request.RejectionReason ?? "Rejected by manager");
        }

        await _leaveRequestRepository.UpdateAsync(leaveRequest, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Send notification
        if (employee != null)
        {
            await _notificationService.SendLeaveApprovalNotificationAsync(
                employee.Email, leaveRequest.Id, request.IsApproved, request.RejectionReason, cancellationToken);
        }

        return MapToDto(leaveRequest, employee!, leaveRequest.LeaveType);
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

