using LeaveManagement.Domain.Entities;

namespace LeaveManagement.Application.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(Employee employee);
}

