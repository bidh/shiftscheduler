using FluentResults;
using Planday.Schedule.Models.Responses;

namespace Planday.Schedule.Queries;
public interface IEmployeeApiClient
{
    Task<Result<EmployeeResponse>> GetEmployeeByIdAsync(long? employeeId, CancellationToken cancellationToken);
}
