using FluentResults;
using Planday.Schedule.Models.Requests;

namespace Planday.Schedule.Api.Validators;

public static class AssignShiftValidator
{
    public static Result Validate(AssignShiftRequest request)
    {
        var result = Result.Ok();

        if (request.ShiftId <= 0)
            result = result.WithError("ShiftId is required and must be greater than 0.");

        if (request.EmployeeId <= 0)
            result = result.WithError("EmployeeId is required and must be greater than 0.");

        return result;
    }
}
