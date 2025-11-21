using LeaveManagement.Domain.Repositories;
using LeaveManagement.Domain.Services;
using LeaveManagement.Domain.ValueObjects;

namespace LeaveManagement.Infrastructure.Services;

public class LeaveValidationService : ILeaveValidationService
{
    private readonly ILeaveBalanceRepository _leaveBalanceRepository;
    private readonly ILeaveRequestRepository _leaveRequestRepository;
    private readonly ILeaveTypeRepository _leaveTypeRepository;

    public LeaveValidationService(
        ILeaveBalanceRepository leaveBalanceRepository,
        ILeaveRequestRepository leaveRequestRepository,
        ILeaveTypeRepository leaveTypeRepository)
    {
        _leaveBalanceRepository = leaveBalanceRepository;
        _leaveRequestRepository = leaveRequestRepository;
        _leaveTypeRepository = leaveTypeRepository;
    }

    public async Task<bool> HasSufficientBalanceAsync(Guid employeeId, Guid leaveTypeId, int days, CancellationToken cancellationToken = default)
    {
        var year = DateTime.UtcNow.Year;
        var balance = await _leaveBalanceRepository.GetByEmployeeAndLeaveTypeAsync(employeeId, leaveTypeId, year, cancellationToken);
        
        if (balance == null)
        {
            // Initialize balance if it doesn't exist
            await _leaveBalanceRepository.InitializeBalanceForNewYearAsync(employeeId, leaveTypeId, year, cancellationToken);
            balance = await _leaveBalanceRepository.GetByEmployeeAndLeaveTypeAsync(employeeId, leaveTypeId, year, cancellationToken);
        }

        return balance != null && balance.Balance >= days;
    }

    public async Task<bool> HasOverlappingLeavesAsync(Guid employeeId, DateTime startDate, DateTime endDate, Guid? excludeLeaveRequestId = null, CancellationToken cancellationToken = default)
    {
        var overlappingLeaves = await _leaveRequestRepository.GetByEmployeeAndDateRangeAsync(employeeId, startDate, endDate, cancellationToken);
        
        if (excludeLeaveRequestId.HasValue)
        {
            overlappingLeaves = overlappingLeaves.Where(l => l.Id != excludeLeaveRequestId.Value);
        }

        return overlappingLeaves.Any();
    }

    public async Task<bool> MeetsAdvanceNoticeRequirementAsync(Guid leaveTypeId, DateTime startDate, CancellationToken cancellationToken = default)
    {
        var leaveType = await _leaveTypeRepository.GetByIdAsync(leaveTypeId, cancellationToken);
        
        // If leave type doesn't exist, fail validation
        if (leaveType == null)
            return false;

        // If no advance notice is required, always pass
        if (!leaveType.MinDaysAdvanceNotice.HasValue)
            return true;

        // Start date cannot be in the past
        if (startDate.Date < DateTime.UtcNow.Date)
            return false;

        // Calculate days between today and start date
        var daysUntilStart = (startDate.Date - DateTime.UtcNow.Date).Days;
        
        // Check if we have enough advance notice
        return daysUntilStart >= leaveType.MinDaysAdvanceNotice.Value;
    }

    public async Task<bool> ExceedsMaxDaysPerYearAsync(Guid employeeId, Guid leaveTypeId, int days, int year, CancellationToken cancellationToken = default)
    {
        var leaveType = await _leaveTypeRepository.GetByIdAsync(leaveTypeId, cancellationToken);
        if (leaveType == null)
            return true;

        var allLeaves = await _leaveRequestRepository.GetByEmployeeIdAsync(employeeId, cancellationToken);
        var approvedDaysThisYear = allLeaves
            .Where(l => l.LeaveTypeId == leaveTypeId && 
                       l.Status == LeaveStatus.Approved && 
                       l.StartDate.Year == year)
            .Sum(l => l.Days);

        return (approvedDaysThisYear + days) > leaveType.MaxDaysPerYear;
    }
}

