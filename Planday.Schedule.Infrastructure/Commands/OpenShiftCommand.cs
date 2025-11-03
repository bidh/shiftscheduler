using Dapper;
using FluentResults;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;
using Planday.Schedule.Commands;
using Planday.Schedule.Infrastructure.Providers.Interfaces;
using Planday.Schedule.Models;
using Planday.Schedule.Models.Requests;

namespace Planday.Schedule.Infrastructure.Commands;
public class OpenShiftCommand(
    IConnectionStringProvider connectionStringProvider,
    ILogger<OpenShiftCommand> logger) : IOpenShiftCommand
{
    private readonly IConnectionStringProvider _connectionStringProvider = connectionStringProvider;
    private readonly ILogger<OpenShiftCommand> _logger = logger;

    public async Task<Result<Shift>> CreateOpenShift(OpenShiftRequest shift, CancellationToken cancellationToken)
    {
        try
        {
            await using var sqlConnection = new SqliteConnection(_connectionStringProvider.GetConnectionString());
            await sqlConnection.OpenAsync(cancellationToken);

            var command = new CommandDefinition(
                    commandText: sql,
                    parameters: new { shift.StartTime, shift.EndTime },
                    cancellationToken: cancellationToken
                );

            var id = await sqlConnection.ExecuteScalarAsync<long>(command).ConfigureAwait(false);

            return Result.Ok(new Shift(id, null, shift.StartTime, shift.EndTime));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error opening a shift");
            return Result.Fail($"Exception occurred: {ex.Message}");
        }        
    }

    private const string sql = @"
                INSERT INTO Shift (Start, End)
                VALUES (@StartTime, @EndTime);
                SELECT last_insert_rowid();";
}
