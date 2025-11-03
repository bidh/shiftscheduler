using Dapper;
using FluentResults;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;
using Planday.Schedule.Infrastructure.Providers.Interfaces;
using Planday.Schedule.Models;
using Planday.Schedule.Queries;

namespace Planday.Schedule.Infrastructure.Queries;
public class GetShiftByIdQuery(
    IConnectionStringProvider connectionStringProvider,
    ILogger<GetShiftByIdQuery> logger) : IGetShiftQueryById
{
    private readonly IConnectionStringProvider _connectionStringProvider = connectionStringProvider;
    private readonly ILogger<GetShiftByIdQuery> _logger = logger;
    public async Task<Result<Shift>> QueryAsync(long id, CancellationToken cancellationToken)
    {
        try
        {
            await using var sqlConnection = new SqliteConnection(_connectionStringProvider.GetConnectionString());
            await sqlConnection.OpenAsync(cancellationToken);

            var command = new CommandDefinition(
                    commandText: sql,
                    parameters: new { Id = id },
                    cancellationToken: cancellationToken
                );

            var shift = await sqlConnection.QuerySingleOrDefaultAsync<Shift>(
                command
            );

            return Result.Ok(shift);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching shift with ID {shiftId}", id);
            return Result.Fail($"Exception occurred: {ex.Message}");
        }
    }

    private const string sql = @"SELECT Id, EmployeeId, Start, End
                                 FROM Shift
                                 WHERE Id = @Id;";
}
