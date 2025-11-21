using LeaveManagement.Application.DTOs;
using LeaveManagement.Domain.Repositories;
using MediatR;

namespace LeaveManagement.Application.UseCases.LeaveTypes;

public class GetLeaveTypesHandler : IRequestHandler<GetLeaveTypesQuery, IEnumerable<LeaveTypeDto>>
{
    private readonly ILeaveTypeRepository _leaveTypeRepository;

    public GetLeaveTypesHandler(ILeaveTypeRepository leaveTypeRepository)
    {
        _leaveTypeRepository = leaveTypeRepository;
    }

    public async Task<IEnumerable<LeaveTypeDto>> Handle(GetLeaveTypesQuery request, CancellationToken cancellationToken)
    {
        var leaveTypes = await _leaveTypeRepository.GetActiveAsync(cancellationToken);
        return leaveTypes.Select(MapToDto);
    }

    private static LeaveTypeDto MapToDto(Domain.Entities.LeaveType leaveType)
    {
        return new LeaveTypeDto
        {
            Id = leaveType.Id,
            Name = leaveType.Name,
            Description = leaveType.Description,
            MaxDaysPerYear = leaveType.MaxDaysPerYear,
            RequiresApproval = leaveType.RequiresApproval,
            IsActive = leaveType.IsActive,
            CanCarryForward = leaveType.CanCarryForward,
            MinDaysAdvanceNotice = leaveType.MinDaysAdvanceNotice
        };
    }
}

