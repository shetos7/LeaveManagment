using LeaveManagement.Application.DTOs;
using MediatR;

namespace LeaveManagement.Application.UseCases.LeaveTypes;

public record GetLeaveTypesQuery : IRequest<IEnumerable<LeaveTypeDto>>;

