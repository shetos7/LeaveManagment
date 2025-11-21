using LeaveManagement.Application.DTOs;
using MediatR;

namespace LeaveManagement.Application.UseCases.Employees;

public record GetRegularEmployeesQuery : IRequest<IEnumerable<EmployeeDto>>;

