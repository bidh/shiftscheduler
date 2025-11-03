using FluentResults;
using Microsoft.Extensions.Caching.Distributed;
using Planday.Schedule.Models;
using Planday.Schedule.Queries;
using System.Text.Json;

namespace Planday.Schedule.Infrastructure.Queries;
public class CachedGetShiftByIdQuery(
    IDistributedCache cache,
    IGetShiftQueryById getShiftQueryById
    ): IGetShiftQueryById
{
    public async Task<Result<Shift>> QueryAsync(long id, CancellationToken cancellationToken)
    {
        var cacheKey = "shift-"+id.ToString();
        var cachedShift = await cache.GetStringAsync(cacheKey, cancellationToken);

        if (!string.IsNullOrEmpty(cachedShift))
        {
            var serializedShift = JsonSerializer.Deserialize<Shift>(cachedShift)!;
            return Result.Ok(serializedShift);
        }

        var shift = await getShiftQueryById.QueryAsync(id, cancellationToken);

        var cacheOptions = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
        };

        await cache.SetStringAsync(cacheKey,
            JsonSerializer.Serialize(shift.Value),
            cacheOptions,
            cancellationToken);
        return shift;
    }
}
