using FluentResults;
using Planday.Schedule.Models;
using Planday.Schedule.Models.Requests;

namespace Planday.Schedule.Commands;
public interface IOpenShiftCommand
{
    Task<Result<Shift>> CreateOpenShift(OpenShiftRequest shift, CancellationToken cancellationToken);
}
