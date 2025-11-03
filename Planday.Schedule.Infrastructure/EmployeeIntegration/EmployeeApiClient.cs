using FluentResults;
using Microsoft.Extensions.Logging;
using Planday.Schedule.Models.Responses;
using Planday.Schedule.Queries;
using System.Net.Http.Json;

namespace Planday.Schedule.Infrastructure.EmployeeIntegration;
public class EmployeeApiClient : IEmployeeApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<EmployeeApiClient> _logger;

    public EmployeeApiClient(HttpClient httpClient, ILogger<EmployeeApiClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }
    public async Task<Result<EmployeeResponse>> GetEmployeeByIdAsync(long? employeeId, CancellationToken cancellationToken)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/employee/{employeeId}", cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var message = $"Employee API returned {response.StatusCode} for EmployeeId {employeeId}";
                _logger.LogWarning(message);
                return Result.Fail(message);
            }

            var employee = await response.Content.ReadFromJsonAsync<EmployeeResponse>(cancellationToken: cancellationToken);

            if (employee is null)
            {
                var msg = $"Employee with ID {employeeId} returned null from API.";
                _logger.LogWarning(msg);
                return Result.Fail(msg);
            }

            return Result.Ok(employee);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching employee with ID {EmployeeId}", employeeId);
            return Result.Fail($"Exception occurred: {ex.Message}");
        }
    }
}
