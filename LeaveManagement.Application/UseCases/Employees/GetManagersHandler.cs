using LeaveManagement.Application.DTOs;
using LeaveManagement.Domain.Repositories;
using MediatR;

namespace LeaveManagement.Application.UseCases.Employees;

public class GetManagersHandler : IRequestHandler<GetManagersQuery, IEnumerable<EmployeeDto>>
{
    private readonly IEmployeeRepository _employeeRepository;

    public GetManagersHandler(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<IEnumerable<EmployeeDto>> Handle(GetManagersQuery request, CancellationToken cancellationToken)
    {
        var managers = await _employeeRepository.GetManagersAsync(cancellationToken);
        return managers.Select(MapToDto);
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

