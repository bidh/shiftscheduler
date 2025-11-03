using Microsoft.AspNetCore.Mvc;
using Planday.Schedule.Api.Mappers;
using Planday.Schedule.Models.Responses;
using Planday.Schedule.Queries;

namespace Planday.Schedule.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShiftController(
        ILogger<ShiftController> logger,
        IGetAllShiftsQuery getAllShiftsQuery,
        IGetShiftQueryById getShiftById,
        IEmployeeApiClient employeeApiClient
        ) : ControllerBase
    {
        /// <summary>
        /// Returns all shifts
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ShiftResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllShifts(CancellationToken cancellationToken)
        {
            var result = await getAllShiftsQuery.QueryAsync(cancellationToken);

            if (result.IsFailed)
            {
                var error = result.Errors[0];
                return StatusCode(StatusCodes.Status500InternalServerError, error.Message);
            }

            var response = result.Value.ToList().Select(x=>ShiftMapper.Map(x));
            return Ok(response);
        }

        /// <summary>
        /// Returns a shift by id
        /// </summary>
        /// <param name="id">Shift id</param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ShiftResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetShiftById(
            [FromRoute]long id,
            CancellationToken cancellationToken)
        {
            if(id <= 0)
            {
                return BadRequest("Id should be greater than 0");
            }

            var shiftResult = await getShiftById.QueryAsync(id, cancellationToken);

            if (shiftResult.IsFailed)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    shiftResult.Errors.Select(e => e.Message));
            }

            if(shiftResult.Value == null)
            {
                return NotFound();
            }

            string? employeeEmail = null;
            if (shiftResult.Value.EmployeeId.HasValue)
            {
                var employeeDetails = await employeeApiClient.GetEmployeeByIdAsync(shiftResult.Value.EmployeeId.Value, cancellationToken);
                if (employeeDetails.IsSuccess)
                    employeeEmail = employeeDetails.Value.Email;
            }

            var response = ShiftMapper.Map(shiftResult.Value, employeeEmail);

            return Ok(response);
        }
    }    
}

