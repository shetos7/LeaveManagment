using LeaveManagement.Application.DTOs;
using MediatR;

namespace LeaveManagement.Application.UseCases.Employees;

public record GetHREmployeesQuery : IRequest<IEnumerable<EmployeeDto>>;

