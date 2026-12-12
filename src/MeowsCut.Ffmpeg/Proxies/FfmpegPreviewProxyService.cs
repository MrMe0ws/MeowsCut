using System.Collections.Concurrent;
using MeowsCut.Core.Abstractions;
using MeowsCut.Core.Configuration;
using MeowsCut.Core.Diagnostics;
using MeowsCut.Ffmpeg.Execution;
using MeowsCut.Ffmpeg.Progress;
using Microsoft.Extensions.Logging;

namespace MeowsCut.Ffmpeg.Proxies;

/// <summary>
/// Копии для предпросмотра: делает их ffmpeg, хранит кэш в папке proxies.
/// </summary>
/// <remarks>
/// Копия пишется в .part и переименовывается после успеха (правило 10):
/// недописанный файл плеер не подхватит. Отмена убивает ffmpeg и удаляет .part.
/// </remarks>
public sealed class FfmpegPreviewProxyService(
    AppPaths paths,
    IMediaToolsetProvider toolsetProvider,
    IProcessRunner processRunner,
    ILogger<FfmpegPreviewProxyService> logger) : IPreviewProxyService
{
    private const string Extension = ".mp4";

    private readonly ConcurrentDictionary<string, Lazy<Task<string>>> _inFlight =
        new(StringComparer.OrdinalIgnoreCase);

    public string? FindReady(string sourcePath)
    {
        try
        {
            if (!File.Exists(sourcePath))
            {
                return null;
            }

            var proxyPath = ProxyPathFor(sourcePath);
            if (!File.Exists(proxyPath))
            {
                return null;
            }

            // Отметка использования: по ней чистка решает, что удалить первым.
            // Дата доступа в NTFS часто не ведётся, поэтому ставим дату изменения.
            File.SetLastWriteTimeUtc(proxyPath, DateTime.UtcNow);
            return proxyPath;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            logger.LogDebug(ex, "Не удалось проверить копию для {Path}", sourcePath);
            return null;
        }
    }

    public Task<string> CreateAsync(
        string sourcePath,
        TimeSpan duration,
        IProgress<double>? progress,
        CancellationToken cancellationToken)
    {
        var proxyPath = ProxyPathFor(sourcePath);

        var work = _inFlight.GetOrAdd(
            proxyPath,
            _ => new Lazy<Task<string>>(() => RunAsync(sourcePath, proxyPath, duration, progress, cancellationToken)));

        return work.Value;
    }

    private async Task<string> RunAsync(
        string sourcePath,
        string proxyPath,
        TimeSpan duration,
        IProgress<double>? progress,
        CancellationToken cancellationToken)
    {
        try
        {
            var toolset = toolsetProvider.Current
                ?? throw new FfmpegNotFoundException("FFmpeg не найден.");

            Directory.CreateDirectory(paths.ProxiesDirectory);

            var partPath = proxyPath + ".part";
            logger.LogInformation("Готовлю копию для просмотра: {Source} → {Proxy}", sourcePath, proxyPath);

            // Сначала с декодированием на видеокарте; не вышло — процессором.
            var result = await EncodeAsync(toolset.FfmpegPath, sourcePath, partPath, true, duration, progress, cancellationToken)
                .ConfigureAwait(false);

            if (!result.Success)
            {
                logger.LogWarning(
                    "Копия с декодированием на видеокарте не вышла (код {Code}), повтор процессором: {Details}",
                    result.ExitCode,
                    string.Join(' ', result.StdErrTail));

                result = await EncodeAsync(toolset.FfmpegPath, sourcePath, partPath, false, duration, progress, cancellationToken)
                    .ConfigureAwait(false);
            }

            if (!result.Success || !File.Exists(partPath))
            {
                TryDelete(partPath);
                throw new FfmpegExecutionException(
                    "Не удалось сделать копию для просмотра.",
                    result.ExitCode,
                    result.StdErrTail,
                    string.Join(' ', PreviewProxyArguments.Build(sourcePath, partPath, false)));
            }

            File.Move(partPath, proxyPath, overwrite: true);
            progress?.Report(1d);

            logger.LogInformation(
                "Копия готова за {Elapsed}: {Proxy}, {Size} МБ",
                result.Elapsed,
                proxyPath,
                new FileInfo(proxyPath).Length / (1024 * 1024));

            return proxyPath;
        }
        finally
        {
            _inFlight.TryRemove(proxyPath, out _);
        }
    }

    private async Task<ProcessResult> EncodeAsync(
        string ffmpegPath,
        string sourcePath,
        string partPath,
        bool hardwareDecoding,
        TimeSpan duration,
        IProgress<double>? progress,
        CancellationToken cancellationToken)
    {
        var arguments = PreviewProxyArguments.Build(sourcePath, partPath, hardwareDecoding);
        var parser = new FfmpegProgressParser();

        try
        {
            return await processRunner.RunAsync(
                new ProcessRequest(ffmpegPath, arguments),
                line =>
                {
                    if (parser.Feed(line) is { OutTime: { } done } && duration > TimeSpan.Zero)
                    {
                        progress?.Report(Math.Clamp(done / duration, 0d, 0.99d));
                    }
                },
                null,
                cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            TryDelete(partPath);
            throw;
        }
    }

    public void TrimCache(long limitBytes, TimeSpan maxAge)
    {
        try
        {
            var folder = new DirectoryInfo(paths.ProxiesDirectory);
            if (!folder.Exists)
            {
                return;
            }

            var now = DateTime.UtcNow;

            // Обрывки после аварийного выхода: недописанная копия никому не нужна.
            foreach (var part in folder.EnumerateFiles("*.part"))
            {
                if (now - part.LastWriteTimeUtc > TimeSpan.FromHours(1) || limitBytes <= 0)
                {
                    TryDelete(part.FullName);
                }
            }

            var entries = folder
                .EnumerateFiles("*" + Extension)
                .Select(file => new ProxyCacheEntry(file.FullName, file.Length, file.LastWriteTimeUtc));

            var doomed = ProxyCachePolicy.SelectForDeletion(entries, limitBytes, maxAge, now);

            foreach (var entry in doomed)
            {
                // Копию, которую сейчас играет предпросмотр, Windows удалить не даст —
                // и правильно: она уйдёт при следующей чистке.
                TryDelete(entry.Path);
            }

            if (doomed.Count > 0)
            {
                logger.LogInformation(
                    "Кэш копий для просмотра: удалено {Count}, освобождено {Size} МБ",
                    doomed.Count,
                    doomed.Sum(entry => entry.SizeBytes) / (1024 * 1024));
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            logger.LogWarning(ex, "Не удалось почистить кэш копий для просмотра");
        }
    }

    private string ProxyPathFor(string sourcePath) =>
        Path.Combine(paths.ProxiesDirectory, SourceFingerprint.Of(sourcePath) + Extension);

    private void TryDelete(string path)
    {
        try
        {
            File.Delete(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            logger.LogDebug(ex, "Не удалось удалить {Path}", path);
        }
    }
}
