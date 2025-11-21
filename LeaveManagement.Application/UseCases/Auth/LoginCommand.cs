using LeaveManagement.Application.DTOs;
using MediatR;

namespace LeaveManagement.Application.UseCases.Auth;

public class LoginCommand : IRequest<AuthResponseDto>
{
    public LoginDto Login { get; set; } = null!;
}

