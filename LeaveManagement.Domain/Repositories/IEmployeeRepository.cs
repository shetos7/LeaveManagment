using LeaveManagement.Domain.Entities;

namespace LeaveManagement.Domain.Repositories;

public interface IEmployeeRepository
{
    Task<Employee?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Employee?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<IEnumerable<Employee>> GetSubordinatesAsync(Guid managerId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Employee>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Employee>> GetManagersAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Employee>> GetHREmployeesAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Employee>> GetRegularEmployeesAsync(CancellationToken cancellationToken = default);
    Task<Employee> AddAsync(Employee employee, CancellationToken cancellationToken = default);
    Task UpdateAsync(Employee employee, CancellationToken cancellationToken = default);
}

