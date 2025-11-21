using LeaveManagement.Application.DTOs;
using MediatR;

namespace LeaveManagement.Application.UseCases.Employees;

public record GetEmployeeQuery(Guid EmployeeId) : IRequest<EmployeeDto>;

