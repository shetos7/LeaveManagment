using LeaveManagement.Application.DTOs;
using LeaveManagement.Application.Interfaces;
using LeaveManagement.Domain.Repositories;
using MediatR;

namespace LeaveManagement.Application.UseCases.Auth;

public class LoginHandler : IRequestHandler<LoginCommand, AuthResponseDto>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public LoginHandler(
        IEmployeeRepository employeeRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService)
    {
        _employeeRepository = employeeRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByEmailAsync(request.Login.Email, cancellationToken);
        if (employee == null)
            throw new UnauthorizedAccessException("Invalid email or password");

        if (string.IsNullOrEmpty(employee.PasswordHash))
            throw new UnauthorizedAccessException("Invalid email or password");

        if (!_passwordHasher.VerifyPassword(request.Login.Password, employee.PasswordHash))
            throw new UnauthorizedAccessException("Invalid email or password");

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

