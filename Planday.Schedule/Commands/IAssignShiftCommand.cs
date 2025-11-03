using FluentResults;
using Planday.Schedule.Models;

namespace Planday.Schedule.Commands;
public interface IAssignShiftCommand
{
    Task<Result<Shift>> AssignOpenShift(long shiftId, long employeeId, CancellationToken cancellationToken);
}
