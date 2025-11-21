using LeaveManagement.Domain.Entities;
using LeaveManagement.Domain.Repositories;
using LeaveManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagement.Infrastructure.Repositories;

public class LeaveBalanceRepository : ILeaveBalanceRepository
{
    private readonly LeaveManagementDbContext _context;

    public LeaveBalanceRepository(LeaveManagementDbContext context)
    {
        _context = context;
    }

    public async Task<LeaveBalance?> GetByEmployeeAndLeaveTypeAsync(Guid employeeId, Guid leaveTypeId, int year, CancellationToken cancellationToken = default)
    {
        return await _context.LeaveBalances
            .Include(lb => lb.LeaveType)
            .FirstOrDefaultAsync(lb => lb.EmployeeId == employeeId && 
                                      lb.LeaveTypeId == leaveTypeId && 
                                      lb.Year == year, cancellationToken);
    }

    public async Task<IEnumerable<LeaveBalance>> GetByEmployeeIdAsync(Guid employeeId, int year, CancellationToken cancellationToken = default)
    {
        return await _context.LeaveBalances
            .Include(lb => lb.LeaveType)
            .Where(lb => lb.EmployeeId == employeeId && lb.Year == year)
            .ToListAsync(cancellationToken);
    }

    public async Task<LeaveBalance> AddAsync(LeaveBalance leaveBalance, CancellationToken cancellationToken = default)
    {
        await _context.LeaveBalances.AddAsync(leaveBalance, cancellationToken);
        return leaveBalance;
    }

    public Task UpdateAsync(LeaveBalance leaveBalance, CancellationToken cancellationToken = default)
    {
        _context.LeaveBalances.Update(leaveBalance);
        return Task.CompletedTask;
    }

    public async Task InitializeBalanceForNewYearAsync(Guid employeeId, Guid leaveTypeId, int year, CancellationToken cancellationToken = default)
    {
        var existingBalance = await GetByEmployeeAndLeaveTypeAsync(employeeId, leaveTypeId, year, cancellationToken);
        if (existingBalance != null)
            return;

        var leaveType = await _context.LeaveTypes.FindAsync([leaveTypeId], cancellationToken);
        if (leaveType == null)
            return;

        var previousYearBalance = await GetByEmployeeAndLeaveTypeAsync(employeeId, leaveTypeId, year - 1, cancellationToken);
        int? carriedForward = null;
        int initialBalance = leaveType.MaxDaysPerYear;

        if (previousYearBalance != null && leaveType.CanCarryForward && previousYearBalance.Balance > 0)
        {
            carriedForward = previousYearBalance.Balance;
            initialBalance += previousYearBalance.Balance;
        }

        var newBalance = new LeaveBalance(employeeId, leaveTypeId, initialBalance, year, carriedForward);
        await AddAsync(newBalance, cancellationToken);
    }
}

