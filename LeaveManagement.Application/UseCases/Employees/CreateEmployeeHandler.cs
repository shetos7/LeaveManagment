using LeaveManagement.Application.DTOs;
using LeaveManagement.Application.Interfaces;
using LeaveManagement.Domain.Entities;
using LeaveManagement.Domain.Repositories;
using MediatR;

namespace LeaveManagement.Application.UseCases.Employees;

public class CreateEmployeeHandler : IRequestHandler<CreateEmployeeCommand, EmployeeDto>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public CreateEmployeeHandler(
        IEmployeeRepository employeeRepository,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork)
    {
        _employeeRepository = employeeRepository;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<EmployeeDto> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var existingEmployee = await _employeeRepository.GetByEmailAsync(request.Employee.Email, cancellationToken);
        if (existingEmployee != null)
            throw new InvalidOperationException("Employee with this email already exists.");

        var hashedPassword = _passwordHasher.HashPassword(request.Employee.Password);

        var employee = new Employee(
            request.Employee.FirstName,
            request.Employee.LastName,
            request.Employee.Email,
            hashedPassword,
            request.Employee.ManagerId,
            request.Employee.IsManager,
            request.Employee.IsHR);

        await _employeeRepository.AddAsync(employee, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Reload to get manager information
        var createdEmployee = await _employeeRepository.GetByIdAsync(employee.Id, cancellationToken);
        if (createdEmployee == null)
            throw new InvalidOperationException("Failed to create employee.");

        return MapToDto(createdEmployee);
    }

    private static EmployeeDto MapToDto(Employee employee)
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

