using LeaveManagement.Domain.Entities;
using LeaveManagement.Domain.Repositories;
using LeaveManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagement.Infrastructure.Repositories;

public class LeaveTypeRepository : ILeaveTypeRepository
{
    private readonly LeaveManagementDbContext _context;

    public LeaveTypeRepository(LeaveManagementDbContext context)
    {
        _context = context;
    }

    public async Task<LeaveType?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.LeaveTypes.FindAsync([id], cancellationToken);
    }

    public async Task<IEnumerable<LeaveType>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.LeaveTypes.ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<LeaveType>> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        return await _context.LeaveTypes
            .Where(lt => lt.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<LeaveType> AddAsync(LeaveType leaveType, CancellationToken cancellationToken = default)
    {
        await _context.LeaveTypes.AddAsync(leaveType, cancellationToken);
        return leaveType;
    }

    public Task UpdateAsync(LeaveType leaveType, CancellationToken cancellationToken = default)
    {
        _context.LeaveTypes.Update(leaveType);
        return Task.CompletedTask;
    }
}

