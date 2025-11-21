using LeaveManagement.Application.DTOs;
using LeaveManagement.Application.Interfaces;
using LeaveManagement.Domain.Entities;
using LeaveManagement.Domain.Repositories;
using MediatR;

namespace LeaveManagement.Application.UseCases.Auth;

public class RegisterHandler : IRequestHandler<RegisterCommand, AuthResponseDto>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterHandler(
        IEmployeeRepository employeeRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService,
        IUnitOfWork unitOfWork)
    {
        _employeeRepository = employeeRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
        _unitOfWork = unitOfWork;
    }

    public async Task<AuthResponseDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var existingEmployee = await _employeeRepository.GetByEmailAsync(request.Register.Email, cancellationToken);
        if (existingEmployee != null)
            throw new InvalidOperationException("Email already exists");

        // Prevent users from registering as managers or HR - these roles must be assigned by administrators
        if (request.Register.IsManager)
            throw new InvalidOperationException("Cannot register as a manager. Manager role must be assigned by an administrator.");
        
        if (request.Register.IsHR)
            throw new InvalidOperationException("Cannot register as HR. HR role must be assigned by an administrator.");

        var hashedPassword = _passwordHasher.HashPassword(request.Register.Password);

        // Always set IsManager and IsHR to false during registration
        var employee = new Employee(
            request.Register.FirstName,
            request.Register.LastName,
            request.Register.Email,
            hashedPassword,
            request.Register.ManagerId,
            isManager: false,  // Force to false - cannot self-register as manager
            isHR: false);      // Force to false - cannot self-register as HR

        await _employeeRepository.AddAsync(employee, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var token = _jwtTokenService.GenerateToken(employee);

        return new AuthResponseDto
        {
            Token = token,
            UserId = employee.Id,
            Email = employee.Email,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            IsManager = employee.IsManager
        };
    }
}

