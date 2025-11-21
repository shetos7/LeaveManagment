using LeaveManagement.Application.UseCases.LeaveTypes;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagment.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LeaveTypesController : ControllerBase
{
    private readonly IMediator _mediator;

    public LeaveTypesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<LeaveManagement.Application.DTOs.LeaveTypeDto>>> GetLeaveTypes()
    {
        var query = new GetLeaveTypesQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}

