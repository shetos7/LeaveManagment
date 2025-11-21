using LeaveManagement.Application.DTOs;
using LeaveManagement.Domain.Repositories;
using MediatR;

namespace LeaveManagement.Application.UseCases.Employees;

public class UpdateEmployeeHandler : IRequestHandler<UpdateEmployeeCommand, EmployeeDto>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateEmployeeHandler(
        IEmployeeRepository employeeRepository,
        IUnitOfWork unitOfWork)
    {
        _employeeRepository = employeeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<EmployeeDto> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId, cancellationToken);
        if (employee == null)
            throw new InvalidOperationException("Employee not found.");

        // Check if email is being changed and if it's already taken
        if (!string.IsNullOrWhiteSpace(request.Employee.Email) && request.Employee.Email != employee.Email)
        {
            var existingEmployee = await _employeeRepository.GetByEmailAsync(request.Employee.Email, cancellationToken);
            if (existingEmployee != null && existingEmployee.Id != request.EmployeeId)
                throw new InvalidOperationException("Email is already taken by another employee.");
        }

        // Update employee information
        employee.UpdateInfo(
            request.Employee.FirstName,
            request.Employee.LastName,
            request.Employee.Email,
            request.Employee.ManagerId,
            request.Employee.IsManager,
            request.Employee.IsHR);

        // Handle IsActive status
        if (request.Employee.IsActive.HasValue)
        {
            if (request.Employee.IsActive.Value)
                employee.Activate();
            else
                employee.Deactivate();
        }

        await _employeeRepository.UpdateAsync(employee, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Reload to get updated information including manager
        var updatedEmployee = await _employeeRepository.GetByIdAsync(employee.Id, cancellationToken);
        if (updatedEmployee == null)
            throw new InvalidOperationException("Failed to update employee.");

        return MapToDto(updatedEmployee);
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

