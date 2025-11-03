namespace Planday.Schedule.Models.Responses;
public sealed record ShiftResponse(
    long Id,
    long? EmployeeId,
    string EmployeeEmail,
    DateTime Start,
    DateTime End);
