using LeaveManagement.Application.DTOs;
using LeaveManagement.Domain.Repositories;
using MediatR;

namespace LeaveManagement.Application.UseCases.Employees;

public class GetRegularEmployeesHandler : IRequestHandler<GetRegularEmployeesQuery, IEnumerable<EmployeeDto>>
{
    private readonly IEmployeeRepository _employeeRepository;

    public GetRegularEmployeesHandler(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<IEnumerable<EmployeeDto>> Handle(GetRegularEmployeesQuery request, CancellationToken cancellationToken)
    {
        var regularEmployees = await _employeeRepository.GetRegularEmployeesAsync(cancellationToken);
        return regularEmployees.Select(MapToDto);
    }

    private static EmployeeDto MapToDto(Domain.Entities.Employee employee)
    {
        return new EmployeeDto
        {
            Id = employee.Id,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email,
            ManagerId = employee.ManagerId,
            ManagerName = employee.Manager != null ? $"{employee.Manager.FirstName} {employee.Manager.LastName}" : null,
            IsManager = employee.IsManager,
            IsHR = employee.IsHR,
            IsActive = employee.IsActive
        };
    }
}

