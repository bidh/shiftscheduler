using FluentResults;
using Planday.Schedule.Models;

namespace Planday.Schedule.Queries;
public interface IGetShiftQueryById
{
    Task<Result<Shift>> QueryAsync(long id, CancellationToken cancellationToken);
}
