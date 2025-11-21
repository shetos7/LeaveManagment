using LeaveManagement.Domain.Entities;

namespace LeaveManagement.Domain.Services;

public interface ILeaveValidationService
{
    Task<bool> HasSufficientBalanceAsync(Guid employeeId, Guid leaveTypeId, int days, CancellationToken cancellationToken = default);
    Task<bool> HasOverlappingLeavesAsync(Guid employeeId, DateTime startDate, DateTime endDate, Guid? excludeLeaveRequestId = null, CancellationToken cancellationToken = default);
    Task<bool> MeetsAdvanceNoticeRequirementAsync(Guid leaveTypeId, DateTime startDate, CancellationToken cancellationToken = default);
    Task<bool> ExceedsMaxDaysPerYearAsync(Guid employeeId, Guid leaveTypeId, int days, int year, CancellationToken cancellationToken = default);
}

