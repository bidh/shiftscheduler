using FluentResults;
using Microsoft.Extensions.Caching.Distributed;
using Planday.Schedule.Models.Responses;
using Planday.Schedule.Queries;
using System.Text.Json;

namespace Planday.Schedule.Infrastructure.EmployeeIntegration;
public class CachedEmployeeApiClient(IDistributedCache cache,
    IEmployeeApiClient employeeApiClient) : IEmployeeApiClient
{
    public async Task<Result<EmployeeResponse>> GetEmployeeByIdAsync(long? employeeId, CancellationToken cancellationToken)
    {
        var cacheKey = "employee-" + employeeId.ToString();
        var cachedEmployee = await cache.GetStringAsync(cacheKey, cancellationToken);

        if (!string.IsNullOrEmpty(cachedEmployee))
        {
            var serializedEmployee = JsonSerializer.Deserialize<EmployeeResponse>(cachedEmployee)!;
            return Result.Ok(serializedEmployee);
        }

        var employee = await employeeApiClient.GetEmployeeByIdAsync(employeeId, cancellationToken);

        var cacheOptions = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
        };

        await cache.SetStringAsync(cacheKey,
            JsonSerializer.Serialize(employee.Value),
            cacheOptions,
            cancellationToken);
        return employee;
    }
}
