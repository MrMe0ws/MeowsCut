using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using MeowsCut.App.Localization;
using MeowsCut.Core.Editing;
using Microsoft.Extensions.Logging;

namespace MeowsCut.App.ViewModels;

/// <summary>
/// Копии для просмотра: файлы, которые Windows сама не играет (ADR-54).
/// </summary>
/// <remarks>
/// Как только проигрыватель не открыл файл, ffmpeg делает его копию в H.264,
/// а заодно — копии остальных файлов проекта в том же кодеке: иначе ролик
/// спотыкался бы на каждом следующем таком клипе. Пока копия готовится,
/// предпросмотр показывает кадры из ffmpeg, а над кадром видно, что происходит
/// и сколько осталось. Готовая копия подхватывается сразу, без перезапуска.
/// </remarks>
public sealed partial class PreviewViewModel
{
    /// <summary>Исходник → его копия; null — копии нет и делать её не просили.</summary>
    private readonly Dictionary<string, string?> _proxyFor = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Файлы, для которых копию уже пробовали сделать, — по второму кругу не идём.</summary>
    private readonly HashSet<string> _proxyAttempted = new(StringComparer.OrdinalIgnoreCase);

    private CancellationTokenSource? _proxyCancellation;

    /// <summary>Над кадром строка о копии: что готовится и сколько осталось.</summary>
    [ObservableProperty]
    private string? _proxyStatus;

    [ObservableProperty]
    private bool _isPreparingProxy;

    /// <summary>Готовность текущей копии, 0–1.</summary>
    [ObservableProperty]
    private double _proxyProgress;

    /// <summary>Что отдать проигрывателю: копию, если она есть, иначе сам файл.</summary>
    private string PlayableFile(string sourcePath)
    {
        if (!_proxyFor.TryGetValue(sourcePath, out var proxy))
        {
            // Копия могла остаться с прошлого раза — тогда файл играет сразу.
            proxy = _proxies.FindReady(sourcePath);
            _proxyFor[sourcePath] = proxy;
        }

        return proxy ?? sourcePath;
    }

    /// <summary>Файл играет через копию: ffmpeg её уже развернул по метке поворота.</summary>
    private bool PlaysViaProxy(string sourcePath) =>
        _proxyFor.TryGetValue(sourcePath, out var proxy) && proxy is not null;

    private void ResetProxies()
    {
        _proxyCancellation?.Cancel();
        _proxyCancellation = null;
        _proxyFor.Clear();
        _proxyAttempted.Clear();
        IsPreparingProxy = false;
        ProxyStatus = null;
    }

    /// <summary>Проигрыватель не открыл файл — пора делать копии.</summary>
    private void OnPlayerUnavailable()
    {
        var failed = _playback.FailedFile;

        if (_project is null || failed is null || IsPreparingProxy)
        {
            return;
        }

        // Не открылась сама копия или файл, с которым копия уже не вышла:
        // остаются кадры из ffmpeg, и об этом прямо сказано над кадром.
        var source = _project.Sources.FirstOrDefault(s =>
            string.Equals(s.FilePath, failed, StringComparison.OrdinalIgnoreCase));

        if (source is null || !_proxyAttempted.Add(source.FilePath))
        {
            ProxyStatus = Strings.PlayerUnavailable;
            return;
        }

        var codec = source.Info.PrimaryVideo?.CodecName;
        var queue = new List<MediaSource> { source };

        queue.AddRange(_project.Sources.Where(other =>
            other != source &&
            !other.IsImage &&
            other.Info.PrimaryVideo?.CodecName is { } otherCodec &&
            string.Equals(otherCodec, codec, StringComparison.OrdinalIgnoreCase) &&
            !PlaysViaProxy(other.FilePath) &&
            _proxyAttempted.Add(other.FilePath)));

        _proxyCancellation = new CancellationTokenSource();
        _ = PrepareProxiesAsync(queue, codec, _proxyCancellation.Token);
    }

    private async Task PrepareProxiesAsync(
        IReadOnlyList<MediaSource> queue,
        string? codec,
        CancellationToken cancellationToken)
    {
        IsPreparingProxy = true;
        var failedAny = false;

        try
        {
            for (var i = 0; i < queue.Count; i++)
            {
                var source = queue[i];
                var number = i + 1;

                ShowProxyProgress(codec, number, queue.Count, 0d);
                var progress = new Progress<double>(value => ShowProxyProgress(codec, number, queue.Count, value));

                try
                {
                    var proxy = await _proxies
                        .CreateAsync(source.FilePath, source.Duration, progress, cancellationToken)
                        .ConfigureAwait(true);

                    _proxyFor[source.FilePath] = proxy;

                    // Готовая копия сразу идёт в дело, если предпросмотр стоит на кадрах.
                    if (_playback.IsPlayerUnavailable)
                    {
                        _playback.ReloadPlayer();
                        RefreshFraming();
                    }
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    failedAny = true;
                    _logger.LogWarning(ex, "Копия для просмотра {Path} не вышла", source.FilePath);
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Проект закрыли — копии больше не нужны, ffmpeg уже остановлен.
            return;
        }
        finally
        {
            IsPreparingProxy = false;
        }

        ProxyStatus = failedAny && _playback.IsPlayerUnavailable ? Strings.PlayerUnavailable : null;

        var settings = _settings.Current;
        _ = Task.Run(() => _proxies.TrimCache(
            settings.ProxyCacheLimitBytes,
            TimeSpan.FromDays(settings.ProxyCacheMaxAgeDays)));
    }

    private void ShowProxyProgress(string? codec, int number, int total, double value)
    {
        var percent = ((int)Math.Round(value * 100)).ToString(CultureInfo.InvariantCulture);

        ProxyProgress = value;
        ProxyStatus = total > 1
            ? string.Format(Strings.ProxyPreparingQueue, number, total, percent)
            : string.Format(Strings.ProxyPreparing, (codec ?? "?").ToUpperInvariant(), percent);
    }
}
