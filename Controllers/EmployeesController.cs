using LeaveManagement.Application.DTOs;
using LeaveManagement.Application.UseCases.Employees;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagment.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmployeesController : BaseController
{
    private readonly IMediator _mediator;

    public EmployeesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [Authorize(Policy = "ManagerOnly")]
    public async Task<ActionResult<EmployeeDto>> CreateEmployee([FromBody] CreateEmployeeDto createDto)
    {
        try
        {
            var command = new CreateEmployeeCommand(createDto);
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EmployeeDto>> GetEmployee(Guid id)
    {
        try
        {
            var query = new GetEmployeeQuery(id);
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    [HttpGet]
    [Authorize(Policy = "ManagerOnly")]
    public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetEmployees()
    {
        var query = new GetEmployeesQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpPut("{id}")]
    [Authorize(Policy = "ManagerOnly")]
    public async Task<ActionResult<EmployeeDto>> UpdateEmployee(Guid id, [FromBody] UpdateEmployeeDto updateDto)
    {
        try
        {
            var command = new UpdateEmployeeCommand(id, updateDto);
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("managers")]
    public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetManagers()
    {
        var query = new GetManagersQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("hr")]
    public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetHREmployees()
    {
        var query = new GetHREmployeesQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("regular")]
    public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetRegularEmployees()
    {
        var query = new GetRegularEmployeesQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}

