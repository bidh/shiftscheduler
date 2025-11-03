using FluentResults;
using Planday.Schedule.Models.Requests;

namespace Planday.Schedule.Api.Validators;

public static class OpenShiftValidator
{
    public static Result Validate(OpenShiftRequest request)
    {
        var result = Result.Ok();

        if (request.StartTime > request.EndTime)
            result = result.WithError("Start time must not be greater than end time.");

        if (request.StartTime.Date != request.EndTime.Date)
            result = result.WithError("Start and end time must be on the same day.");

        return result;
    }
}
