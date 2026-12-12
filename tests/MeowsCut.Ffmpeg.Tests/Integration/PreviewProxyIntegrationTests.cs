using FluentAssertions;
using MeowsCut.Core.Abstractions;
using MeowsCut.Core.Configuration;
using MeowsCut.Core.Media;
using MeowsCut.Ffmpeg.Execution;
using MeowsCut.Ffmpeg.Probing;
using MeowsCut.Ffmpeg.Proxies;
using MeowsCut.Ffmpeg.Toolset;
using Microsoft.Extensions.Logging.Abstractions;

namespace MeowsCut.Ffmpeg.Tests.Integration;

/// <summary>
/// Копия для просмотра на настоящем ffmpeg: из HEVC выходит H.264 той же длины,
/// не выше 720 строк, и кэш её находит при следующем открытии.
/// </summary>
[Trait("Category", "RequiresFfmpeg")]
public sealed class PreviewProxyIntegrationTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "meowscut-tests", Guid.NewGuid().ToString("N"));
    private readonly ProcessRunner _runner = new(NullLogger<ProcessRunner>.Instance);
    private readonly AppPaths _paths;

    public PreviewProxyIntegrationTests()
    {
        Directory.CreateDirectory(_root);
        _paths = new AppPaths(_root, _root, _root);
    }

    public void Dispose()
    {
        try
        {
            Directory.Delete(_root, recursive: true);
        }
        catch (IOException)
        {
            // Временные файлы — не повод падать в тесте.
        }
    }

    [FfmpegFact]
    public async Task Hevc_source_becomes_a_playable_h264_copy_of_the_same_length()
    {
        var source = await CreateHevcAsync("запись HEVC.mp4", seconds: 4);
        var service = CreateService();
        var reports = new List<double>();

        service.FindReady(source).Should().BeNull();

        var proxy = await service.CreateAsync(source, TimeSpan.FromSeconds(4), new SyncProgress(reports.Add), CancellationToken.None);

        File.Exists(proxy).Should().BeTrue();
        File.Exists(proxy + ".part").Should().BeFalse();
        service.FindReady(source).Should().Be(proxy);
        reports.Should().NotBeEmpty().And.Contain(1d);

        var info = await new FfprobeMediaProbe(CreateToolsetProvider(), _runner, NullLogger<FfprobeMediaProbe>.Instance)
            .ProbeAsync(proxy, CancellationToken.None);

        info.PrimaryVideo!.CodecName.Should().Be("h264");
        info.PrimaryVideo.Size.Height.Should().Be(720);
        info.HasAudio.Should().BeTrue();
        info.Duration.Should().BeCloseTo(TimeSpan.FromSeconds(4), TimeSpan.FromMilliseconds(200));
    }

    [FfmpegFact]
    public async Task Cancelling_leaves_no_partial_file()
    {
        var source = await CreateHevcAsync("отмена.mp4", seconds: 20);
        using var cancellation = new CancellationTokenSource(TimeSpan.FromMilliseconds(300));

        var act = () => CreateService().CreateAsync(source, TimeSpan.FromSeconds(20), null, cancellation.Token);

        await act.Should().ThrowAsync<OperationCanceledException>();
        Directory.EnumerateFiles(_paths.ProxiesDirectory).Should().BeEmpty();
    }

    private FfmpegPreviewProxyService CreateService() =>
        new(_paths, CreateToolsetProvider(), _runner, NullLogger<FfmpegPreviewProxyService>.Instance);

    private async Task<string> CreateHevcAsync(string fileName, int seconds)
    {
        var path = Path.Combine(_root, fileName);

        var result = await _runner.RunAsync(
            new ProcessRequest(FfmpegTestEnvironment.FfmpegPath!,
            [
                "-hide_banner", "-y", "-nostdin", "-loglevel", "error",
                "-f", "lavfi", "-i", $"testsrc2=size=1920x1080:rate=30:duration={seconds}",
                "-f", "lavfi", "-i", $"sine=frequency=440:duration={seconds}",
                "-c:v", "libx265", "-preset", "ultrafast", "-x265-params", "log-level=error",
                "-c:a", "aac", "-shortest", path
            ]),
            null,
            null,
            CancellationToken.None);

        result.Success.Should().BeTrue(string.Join('\n', result.StdErrTail));
        return path;
    }

    private static IMediaToolsetProvider CreateToolsetProvider()
    {
        var provider = new MediaToolsetProvider();
        provider.Set(new MediaToolset(
            FfmpegTestEnvironment.FfmpegPath!,
            FfmpegTestEnvironment.FfprobePath!,
            "test",
            ToolsetSource.LocalAppData,
            MediaCapabilities.Empty));

        return provider;
    }

    /// <summary>Progress без контекста синхронизации: отчёты приходят сразу, а не когда-нибудь.</summary>
    private sealed class SyncProgress(Action<double> report) : IProgress<double>
    {
        public void Report(double value)
        {
            lock (this)
            {
                report(value);
            }
        }
    }
}
