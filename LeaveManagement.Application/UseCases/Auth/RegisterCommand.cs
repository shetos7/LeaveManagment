using LeaveManagement.Application.DTOs;
using MediatR;

namespace LeaveManagement.Application.UseCases.Auth;

public class RegisterCommand : IRequest<AuthResponseDto>
{
    public RegisterDto Register { get; set; } = null!;
}

