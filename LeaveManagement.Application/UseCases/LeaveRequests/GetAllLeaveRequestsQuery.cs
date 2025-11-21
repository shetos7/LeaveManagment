using LeaveManagement.Application.DTOs;
using MediatR;

namespace LeaveManagement.Application.UseCases.LeaveRequests;

public record GetAllLeaveRequestsQuery : IRequest<IEnumerable<LeaveRequestDto>>;

