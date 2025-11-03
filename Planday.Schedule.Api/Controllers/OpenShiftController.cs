using Microsoft.AspNetCore.Mvc;
using Planday.Schedule.Api.Mappers;
using Planday.Schedule.Api.Validators;
using Planday.Schedule.Commands;
using Planday.Schedule.Models.Requests;
using Planday.Schedule.Models.Responses;

namespace Planday.Schedule.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OpenShiftController(
        ILogger<OpenShiftController> logger,
        IOpenShiftCommand openShiftCommand) : ControllerBase
    {
        private readonly ILogger<OpenShiftController> _logger = logger;
        private readonly IOpenShiftCommand _openShiftCommand = openShiftCommand;

        /// <summary>
        /// Creates an open shift without assigning any employee
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(typeof(ShiftResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] OpenShiftRequest request, CancellationToken cancellationToken)
        {
            var validationResult = OpenShiftValidator.Validate(request);

            if (validationResult.IsFailed)
            {
                foreach (var error in validationResult.Errors)
                {
                    _logger.LogWarning("Validation failed for OpenShift: {Error}", error.Message);
                }
                return BadRequest(validationResult.Errors.Select(e => e.Message));
            }

            var createdShiftResult = await _openShiftCommand.CreateOpenShift(request, cancellationToken);

            if (createdShiftResult.IsFailed)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    createdShiftResult.Errors.Select(e => e.Message));
            }

            var response = ShiftMapper.Map(createdShiftResult.Value);

            return Created(string.Empty, response);
        }
    }
}
