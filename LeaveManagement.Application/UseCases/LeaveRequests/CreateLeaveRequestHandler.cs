using LeaveManagement.Application.DTOs;
using LeaveManagement.Application.Interfaces;
using LeaveManagement.Domain.Entities;
using LeaveManagement.Domain.Repositories;
using LeaveManagement.Domain.Services;
using MediatR;

namespace LeaveManagement.Application.UseCases.LeaveRequests;

public class CreateLeaveRequestHandler : IRequestHandler<CreateLeaveRequestCommand, LeaveRequestDto>
{
    private readonly ILeaveRequestRepository _leaveRequestRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly ILeaveTypeRepository _leaveTypeRepository;
    private readonly ILeaveBalanceRepository _leaveBalanceRepository;
    private readonly ILeaveValidationService _validationService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly INotificationService _notificationService;

    public CreateLeaveRequestHandler(
        ILeaveRequestRepository leaveRequestRepository,
        IEmployeeRepository employeeRepository,
        ILeaveTypeRepository leaveTypeRepository,
        ILeaveBalanceRepository leaveBalanceRepository,
        ILeaveValidationService validationService,
        IUnitOfWork unitOfWork,
        INotificationService notificationService)
    {
        _leaveRequestRepository = leaveRequestRepository;
        _employeeRepository = employeeRepository;
        _leaveTypeRepository = leaveTypeRepository;
        _leaveBalanceRepository = leaveBalanceRepository;
        _validationService = validationService;
        _unitOfWork = unitOfWork;
        _notificationService = notificationService;
    }

    public async Task<LeaveRequestDto> Handle(CreateLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId, cancellationToken);
        if (employee == null)
            throw new InvalidOperationException("Employee not found");

        var leaveType = await _leaveTypeRepository.GetByIdAsync(request.LeaveRequest.LeaveTypeId, cancellationToken);
        if (leaveType == null || !leaveType.IsActive)
            throw new InvalidOperationException("Leave type not found or inactive");

        // Validate date range
        if (request.LeaveRequest.StartDate.Date < DateTime.UtcNow.Date)
            throw new InvalidOperationException("Leave start date cannot be in the past");

        if (request.LeaveRequest.EndDate.Date < request.LeaveRequest.StartDate.Date)
            throw new InvalidOperationException("Leave end date cannot be before start date");

        var days = (request.LeaveRequest.EndDate.Date - request.LeaveRequest.StartDate.Date).Days + 1;
        if (days <= 0)
            throw new InvalidOperationException("Invalid date range");

        // Validate leave request
        if (!await _validationService.HasSufficientBalanceAsync(request.EmployeeId, request.LeaveRequest.LeaveTypeId, days, cancellationToken))
            throw new InvalidOperationException("Insufficient leave balance");

        if (await _validationService.HasOverlappingLeavesAsync(request.EmployeeId, request.LeaveRequest.StartDate, request.LeaveRequest.EndDate, null, cancellationToken))
            throw new InvalidOperationException("Leave request overlaps with existing leave");

        if (!await _validationService.MeetsAdvanceNoticeRequirementAsync(request.LeaveRequest.LeaveTypeId, request.LeaveRequest.StartDate, cancellationToken))
        {
            var leaveTypeForError = await _leaveTypeRepository.GetByIdAsync(request.LeaveRequest.LeaveTypeId, cancellationToken);
            var minDays = leaveTypeForError?.MinDaysAdvanceNotice ?? 0;
            var daysUntilStart = (request.LeaveRequest.StartDate.Date - DateTime.UtcNow.Date).Days;
            throw new InvalidOperationException(
                $"Leave request does not meet advance notice requirement. This leave type requires {minDays} day(s) advance notice. You have {daysUntilStart} day(s) until the start date.");
        }

        var year = request.LeaveRequest.StartDate.Year;
        if (await _validationService.ExceedsMaxDaysPerYearAsync(request.EmployeeId, request.LeaveRequest.LeaveTypeId, days, year, cancellationToken))
            throw new InvalidOperationException("Leave request exceeds maximum days per year");

        // Create leave request
        var leaveRequest = new LeaveRequest(
            request.EmployeeId,
            request.LeaveRequest.LeaveTypeId,
            request.LeaveRequest.StartDate,
            request.LeaveRequest.EndDate,
            request.LeaveRequest.Reason
        );

        // Auto-approve if approval not required
        if (!leaveType.RequiresApproval)
        {
            leaveRequest.Approve(request.EmployeeId); // Self-approval for auto-approve types
            
            // Deduct balance
            var balance = await _leaveBalanceRepository.GetByEmployeeAndLeaveTypeAsync(
                request.EmployeeId, request.LeaveRequest.LeaveTypeId, year, cancellationToken);
            if (balance != null)
            {
                balance.Deduct(days);
                await _leaveBalanceRepository.UpdateAsync(balance, cancellationToken);
            }
        }

        await _leaveRequestRepository.AddAsync(leaveRequest, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Send notification
        if (leaveType.RequiresApproval && employee.ManagerId.HasValue)
        {
            var manager = await _employeeRepository.GetByIdAsync(employee.ManagerId.Value, cancellationToken);
            if (manager != null)
            {
                await _notificationService.SendLeaveRequestNotificationAsync(
                    employee.Email, manager.Email, leaveRequest.Id, cancellationToken);
            }
        }

        return MapToDto(leaveRequest, employee, leaveType);
    }

    private static LeaveRequestDto MapToDto(LeaveRequest leaveRequest, Employee employee, LeaveType leaveType)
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

