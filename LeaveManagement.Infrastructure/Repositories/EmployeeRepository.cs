using LeaveManagement.Domain.Entities;
using LeaveManagement.Domain.Repositories;
using LeaveManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagement.Infrastructure.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly LeaveManagementDbContext _context;

    public EmployeeRepository(LeaveManagementDbContext context)
    {
        _context = context;
    }

    public async Task<Employee?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Employees
            .Include(e => e.Manager)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<Employee?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _context.Employees
            .Include(e => e.Manager)
            .FirstOrDefaultAsync(e => e.Email == email, cancellationToken);
    }

    public async Task<IEnumerable<Employee>> GetSubordinatesAsync(Guid managerId, CancellationToken cancellationToken = default)
    {
        return await _context.Employees
            .Where(e => e.ManagerId == managerId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Employee>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Employees
            .Include(e => e.Manager)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Employee>> GetManagersAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Employees
            .Include(e => e.Manager)
            .Where(e => e.IsManager && e.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Employee>> GetHREmployeesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Employees
            .Include(e => e.Manager)
            .Where(e => e.IsHR && e.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Employee>> GetRegularEmployeesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Employees
            .Include(e => e.Manager)
            .Where(e => !e.IsManager && !e.IsHR && e.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<Employee> AddAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        await _context.Employees.AddAsync(employee, cancellationToken);
        return employee;
    }

    public Task UpdateAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        _context.Employees.Update(employee);
        return Task.CompletedTask;
    }
}

