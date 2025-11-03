using Microsoft.AspNetCore.Mvc;
using Planday.Schedule.Api.Mappers;
using Planday.Schedule.Api.Validators;
using Planday.Schedule.Commands;
using Planday.Schedule.Models.Requests;
using Planday.Schedule.Models.Responses;

namespace Planday.Schedule.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class AssignShiftController(
        ILogger<AssignShiftController> logger,
        IAssignShiftCommand assignShiftCommand
    ) : ControllerBase
{
    private readonly ILogger<AssignShiftController> _logger = logger;
    private readonly IAssignShiftCommand _assignShiftCommand = assignShiftCommand;

    /// <summary>
    /// Assigns shift to an employee
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPut]
    [ProducesResponseType(typeof(ShiftResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Assign([FromBody] AssignShiftRequest request, CancellationToken cancellationToken)
    {
        var validationResult = AssignShiftValidator.Validate(request);
        if (validationResult.IsFailed)
        {
            _logger.LogWarning(
                "Validation failed for assigning shift {ShiftId} to employee {EmployeeId}: {Errors}",
                request.ShiftId,
                request.EmployeeId,
                string.Join(", ", validationResult.Errors.Select(e => e.Message))
            );

            return BadRequest(validationResult.Errors.Select(e => e.Message));
        }

        var shiftResult = await _assignShiftCommand.AssignOpenShift(request.ShiftId, request.EmployeeId, cancellationToken);

        if (shiftResult.IsFailed)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                shiftResult.Errors.Select(e => e.Message));
        }
        var response = ShiftMapper.Map(shiftResult.Value);
        return Ok(response);
    }
}
