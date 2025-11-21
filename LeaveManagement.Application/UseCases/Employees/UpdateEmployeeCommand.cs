using LeaveManagement.Application.DTOs;
using MediatR;

namespace LeaveManagement.Application.UseCases.Employees;

public record UpdateEmployeeCommand(Guid EmployeeId, UpdateEmployeeDto Employee) : IRequest<EmployeeDto>;

