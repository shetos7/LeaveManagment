using LeaveManagement.Application.DTOs;
using MediatR;

namespace LeaveManagement.Application.UseCases.Employees;

public record CreateEmployeeCommand(CreateEmployeeDto Employee) : IRequest<EmployeeDto>;

