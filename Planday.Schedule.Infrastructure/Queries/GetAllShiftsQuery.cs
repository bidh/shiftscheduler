using Dapper;
using FluentResults;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;
using Planday.Schedule.Infrastructure.Providers.Interfaces;
using Planday.Schedule.Models;
using Planday.Schedule.Queries;

namespace Planday.Schedule.Infrastructure.Queries
{
    public class GetAllShiftsQuery(
        ILogger<GetAllShiftsQuery> logger,
        IConnectionStringProvider connectionStringProvider) : IGetAllShiftsQuery
    {
        private readonly IConnectionStringProvider _connectionStringProvider = connectionStringProvider;
        private readonly ILogger<GetAllShiftsQuery> _logger=logger;
        public async Task<Result<IReadOnlyCollection<Shift>>> QueryAsync(CancellationToken cancellationToken)
        {
            try
            {
                await using var sqlConnection = new SqliteConnection(_connectionStringProvider.GetConnectionString());
                var shifts = await sqlConnection.QueryAsync<Shift>(Sql, cancellationToken);                
                return Result.Ok((IReadOnlyCollection<Shift>)shifts);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching shifts");
                return Result.Fail($"Exception occurred: {ex.Message}");
            }            
        }

        private const string Sql = @"SELECT Id, EmployeeId, Start, End FROM Shift;";
    }    
}

