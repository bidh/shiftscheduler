using Dapper;
using FluentResults;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;
using Planday.Schedule.Commands;
using Planday.Schedule.Infrastructure.Providers.Interfaces;
using Planday.Schedule.Models;

namespace Planday.Schedule.Infrastructure.Commands;
public class AssignShiftCommand(
    IConnectionStringProvider connectionStringProvider,
    ILogger<AssignShiftCommand> logger) : IAssignShiftCommand
{
    private readonly IConnectionStringProvider _connectionStringProvider = connectionStringProvider;
    private readonly ILogger<AssignShiftCommand> _logger = logger;

    public async Task<Result<Shift>> AssignOpenShift(long shiftId, long employeeId, CancellationToken cancellationToken)
    {
        try
        {
            await using var connection = new SqliteConnection(_connectionStringProvider.GetConnectionString());
            await connection.OpenAsync(cancellationToken);

            var shift = await connection.QueryFirstOrDefaultAsync<Shift>(
                "SELECT Id, EmployeeId, Start, End FROM Shift WHERE Id = @Id",
                new { Id = shiftId });

            if (shift == null)
                return Result.Fail("Shift does not exist.");

            if (shift.EmployeeId != null)
                return Result.Fail("Shift is already assigned to an employee.");

            var employeeExists = await connection.QueryFirstOrDefaultAsync<int?>(
                    new CommandDefinition(
                        "SELECT 1 FROM Employee WHERE Id = @EmployeeId LIMIT 1;",
                        new { EmployeeId = employeeId },
                        cancellationToken: cancellationToken
                    )
                );

            if (employeeExists is null)
                return Result.Fail($"Employee with Id {employeeId} does not exist.");

            var overlappingShifts = await connection.QueryAsync<Shift>(
                @"SELECT Id, EmployeeId, Start, End 
              FROM Shift
              WHERE EmployeeId = @EmployeeId 
                AND ((Start < @ShiftEnd AND End > @ShiftStart))",
                new { EmployeeId = employeeId, ShiftStart = shift.Start, ShiftEnd = shift.End });

            if (overlappingShifts.Any())
                return Result.Fail("Employee already has a shift overlapping this time.");

            var updateCommand = new CommandDefinition(
                "UPDATE Shift SET EmployeeId = @EmployeeId WHERE Id = @ShiftId",
                new { EmployeeId = employeeId, ShiftId = shiftId },
                cancellationToken: cancellationToken
            );

            await connection.ExecuteAsync(updateCommand);

            var updatedShift = new Shift(shift.Id, employeeId, shift.Start, shift.End);
            return Result.Ok(updatedShift);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error assigning shift");
            return Result.Fail($"Exception occurred: {ex.Message}");
        }
        
    }
}
