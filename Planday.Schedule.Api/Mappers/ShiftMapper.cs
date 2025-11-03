using Planday.Schedule.Models;
using Planday.Schedule.Models.Responses;

namespace Planday.Schedule.Api.Mappers;

public static class ShiftMapper
{
    public static ShiftResponse Map(Shift shift, string? employeeEmail = null)
    {
        if (shift == null) throw new ArgumentNullException(nameof(shift));

        return new ShiftResponse(
            shift.Id,
            shift.EmployeeId,
            employeeEmail,
            shift.Start,
            shift.End
        );
    }
}
