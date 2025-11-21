using LeaveManagement.Domain.Entities;

namespace LeaveManagement.Domain.Repositories;

public interface ILeaveBalanceRepository
{
    Task<LeaveBalance?> GetByEmployeeAndLeaveTypeAsync(Guid employeeId, Guid leaveTypeId, int year, CancellationToken cancellationToken = default);
    Task<IEnumerable<LeaveBalance>> GetByEmployeeIdAsync(Guid employeeId, int year, CancellationToken cancellationToken = default);
    Task<LeaveBalance> AddAsync(LeaveBalance leaveBalance, CancellationToken cancellationToken = default);
    Task UpdateAsync(LeaveBalance leaveBalance, CancellationToken cancellationToken = default);
    Task InitializeBalanceForNewYearAsync(Guid employeeId, Guid leaveTypeId, int year, CancellationToken cancellationToken = default);
}

