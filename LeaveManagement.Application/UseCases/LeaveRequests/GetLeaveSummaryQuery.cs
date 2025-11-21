using LeaveManagement.Application.DTOs;
using MediatR;

namespace LeaveManagement.Application.UseCases.LeaveRequests;

public class GetLeaveSummaryQuery : IRequest<LeaveSummaryDto>
{
    public Guid EmployeeId { get; set; }
    public int Year { get; set; } = DateTime.Now.Year;
}

