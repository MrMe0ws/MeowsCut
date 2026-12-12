namespace MeowsCut.Ffmpeg.Proxies;

/// <summary>Копия в кэше: сколько весит и когда ею пользовались последний раз.</summary>
public sealed record ProxyCacheEntry(string Path, long SizeBytes, DateTime LastUsedUtc);

/// <summary>
/// Какие копии удалить, чтобы кэш не разрастался.
/// </summary>
/// <remarks>
/// Копии тяжелее миниатюр на порядки, поэтому правил два: давно не нужные уходят
/// по возрасту, а сверх предела — самые давние. Последняя использованная копия
/// остаётся всегда, даже если одна весит больше предела: её прямо сейчас смотрят,
/// и удалить её значило бы заставить делать её заново при следующем открытии.
/// </remarks>
public static class ProxyCachePolicy
{
    public static IReadOnlyList<ProxyCacheEntry> SelectForDeletion(
        IEnumerable<ProxyCacheEntry> entries,
        long limitBytes,
        TimeSpan maxAge,
        DateTime nowUtc)
    {
        var ordered = entries.OrderByDescending(entry => entry.LastUsedUtc).ToList();

        if (ordered.Count == 0)
        {
            return [];
        }

        var doomed = new List<ProxyCacheEntry>();
        long kept = ordered[0].SizeBytes;

        foreach (var entry in ordered.Skip(1))
        {
            var tooOld = nowUtc - entry.LastUsedUtc > maxAge;
            var overLimit = kept + entry.SizeBytes > limitBytes;

            if (tooOld || overLimit)
            {
                doomed.Add(entry);
                continue;
            }

            kept += entry.SizeBytes;
        }

        // Самую свежую копию трогаем, только когда кэш просят очистить целиком.
        if (limitBytes <= 0 && maxAge <= TimeSpan.Zero)
        {
            doomed.Add(ordered[0]);
        }

        return doomed;
    }
}
