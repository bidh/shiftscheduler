using FluentResults;
using Planday.Schedule.Models;
namespace Planday.Schedule.Queries
{
    public interface IGetAllShiftsQuery
    {
        Task<Result<IReadOnlyCollection<Shift>>> QueryAsync(CancellationToken cancellationToken);
    }    
}

