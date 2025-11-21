using LeaveManagement.Application.DTOs;
using LeaveManagement.Domain.Repositories;
using MediatR;

namespace LeaveManagement.Application.UseCases.LeaveRequests;

public class CancelLeaveRequestHandler : IRequestHandler<CancelLeaveRequestCommand, LeaveRequestDto>
{
    private readonly ILeaveRequestRepository _leaveRequestRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly ILeaveBalanceRepository _leaveBalanceRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CancelLeaveRequestHandler(
        ILeaveRequestRepository leaveRequestRepository,
        IEmployeeRepository employeeRepository,
        ILeaveBalanceRepository leaveBalanceRepository,
        IUnitOfWork unitOfWork)
    {
        _leaveRequestRepository = leaveRequestRepository;
        _employeeRepository = employeeRepository;
        _leaveBalanceRepository = leaveBalanceRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<LeaveRequestDto> Handle(CancelLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        var leaveRequest = await _leaveRequestRepository.GetByIdAsync(request.LeaveRequestId, cancellationToken);
        if (leaveRequest == null)
            throw new InvalidOperationException("Leave request not found");

        if (leaveRequest.EmployeeId != request.EmployeeId)
            throw new UnauthorizedAccessException("You can only cancel your own leave requests");

        // Restore balance if leave was approved
        if (leaveRequest.Status == LeaveManagement.Domain.ValueObjects.LeaveStatus.Approved)
        {
            var year = leaveRequest.StartDate.Year;
            var balance = await _leaveBalanceRepository.GetByEmployeeAndLeaveTypeAsync(
                leaveRequest.EmployeeId, leaveRequest.LeaveTypeId, year, cancellationToken);
            if (balance != null)
            {
                balance.Add(leaveRequest.Days);
                await _leaveBalanceRepository.UpdateAsync(balance, cancellationToken);
            }
        }

        leaveRequest.Cancel();
        await _leaveRequestRepository.UpdateAsync(leaveRequest, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var employee = await _employeeRepository.GetByIdAsync(leaveRequest.EmployeeId, cancellationToken);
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

