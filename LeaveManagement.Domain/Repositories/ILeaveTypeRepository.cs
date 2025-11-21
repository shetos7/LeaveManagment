using LeaveManagement.Domain.Entities;

namespace LeaveManagement.Domain.Repositories;

public interface ILeaveTypeRepository
{
    Task<LeaveType?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<LeaveType>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<LeaveType>> GetActiveAsync(CancellationToken cancellationToken = default);
    Task<LeaveType> AddAsync(LeaveType leaveType, CancellationToken cancellationToken = default);
    Task UpdateAsync(LeaveType leaveType, CancellationToken cancellationToken = default);
}

