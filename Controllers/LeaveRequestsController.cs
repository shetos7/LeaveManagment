using LeaveManagement.Application.DTOs;
using LeaveManagement.Application.UseCases.LeaveRequests;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagment.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LeaveRequestsController : BaseController
{
    private readonly IMediator _mediator;

    public LeaveRequestsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<ActionResult<LeaveRequestDto>> CreateLeaveRequest([FromBody] CreateLeaveRequestDto createDto)
    {
        try
        {
            var employeeId = GetCurrentUserId();
            var command = new CreateLeaveRequestCommand
            {
                EmployeeId = employeeId,
                LeaveRequest = createDto
            };
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { error = ex.Message });
        }
    }

    [HttpPost("{id}/approve")]
    [Authorize(Policy = "ManagerOrHR")]
    public async Task<ActionResult<LeaveRequestDto>> ApproveLeaveRequest(Guid id, [FromBody] ApproveLeaveRequestDto approveDto)
    {
        try
        {
            var managerId = GetCurrentUserId();
            var command = new ApproveLeaveRequestCommand
            {
                LeaveRequestId = id,
                ManagerId = managerId,
                IsApproved = approveDto.IsApproved,
                RejectionReason = approveDto.RejectionReason
            };
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { error = ex.Message });
        }
    }

    [HttpPost("{id}/cancel")]
    public async Task<ActionResult<LeaveRequestDto>> CancelLeaveRequest(Guid id)
    {
        try
        {
            var employeeId = GetCurrentUserId();
            var command = new CancelLeaveRequestCommand
            {
                LeaveRequestId = id,
                EmployeeId = employeeId
            };
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { error = ex.Message });
        }
    }

    [HttpGet("summary")]
    public async Task<ActionResult<LeaveSummaryDto>> GetLeaveSummary([FromQuery] int year)
    {
        var employeeId = GetCurrentUserId();
        var query = new GetLeaveSummaryQuery { EmployeeId = employeeId, Year = year };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("pending")]
    [Authorize(Policy = "ManagerOrHR")]
    public async Task<ActionResult<IEnumerable<LeaveRequestDto>>> GetPendingApprovals()
    {
        var managerId = GetCurrentUserId();
        var query = new GetPendingApprovalsQuery { ManagerId = managerId };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("all")]
    [Authorize(Policy = "HROnly")]
    public async Task<ActionResult<IEnumerable<LeaveRequestDto>>> GetAllLeaveRequests()
    {
        var query = new GetAllLeaveRequestsQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}

