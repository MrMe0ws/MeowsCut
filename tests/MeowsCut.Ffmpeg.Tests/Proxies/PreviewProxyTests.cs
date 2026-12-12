using FluentAssertions;
using MeowsCut.Ffmpeg.Proxies;

namespace MeowsCut.Ffmpeg.Tests.Proxies;

public class PreviewProxyArgumentsTests
{
    [Fact]
    public void Proxy_is_h264_720p_with_a_keyframe_every_second()
    {
        var arguments = PreviewProxyArguments.Build(@"D:\видео\запись.mp4", @"C:\кэш\копия.mp4.part", hardwareDecoding: false);

        arguments.Should().ContainInOrder("-i", @"D:\видео\запись.mp4");
        arguments.Should().ContainInOrder("-c:v", "libx264");
        arguments.Should().ContainInOrder("-pix_fmt", "yuv420p");
        arguments.Should().ContainInOrder("-vf", "scale=-2:'min(720,ih)'");
        arguments.Should().ContainInOrder("-force_key_frames", "expr:gte(t,n_forced*1)");
        arguments.Should().ContainInOrder("-map", "0:a:0?");
        arguments.Should().ContainInOrder("-f", "mp4", @"C:\кэш\копия.mp4.part");
        arguments.Should().NotContain("-hwaccel");
    }

    [Fact]
    public void Hardware_decoding_goes_before_the_input()
    {
        var arguments = PreviewProxyArguments.Build("in.mp4", "out.part", hardwareDecoding: true).ToList();

        arguments.IndexOf("-hwaccel").Should().BeLessThan(arguments.IndexOf("-i"));
    }
}

public class ProxyCachePolicyTests
{
    private const long Mb = 1024 * 1024;
    private static readonly DateTime Now = new(2026, 12, 13, 12, 0, 0, DateTimeKind.Utc);

    private static ProxyCacheEntry Entry(string name, long mb, double daysAgo) =>
        new(name, mb * Mb, Now - TimeSpan.FromDays(daysAgo));

    [Fact]
    public void Oldest_copies_go_first_when_the_cache_is_over_the_limit()
    {
        var entries = new[] { Entry("old", 400, 3), Entry("mid", 400, 2), Entry("new", 400, 1) };

        var doomed = ProxyCachePolicy.SelectForDeletion(entries, 900 * Mb, TimeSpan.FromDays(14), Now);

        doomed.Select(e => e.Path).Should().Equal("old");
    }

    [Fact]
    public void Copies_unused_for_too_long_are_removed_even_under_the_limit()
    {
        var entries = new[] { Entry("stale", 10, 20), Entry("fresh", 10, 1) };

        var doomed = ProxyCachePolicy.SelectForDeletion(entries, 3000 * Mb, TimeSpan.FromDays(14), Now);

        doomed.Select(e => e.Path).Should().Equal("stale");
    }

    [Fact]
    public void The_latest_copy_stays_even_if_it_alone_is_over_the_limit()
    {
        var entries = new[] { Entry("huge", 5000, 30) };

        ProxyCachePolicy.SelectForDeletion(entries, 3000 * Mb, TimeSpan.FromDays(14), Now)
            .Should().BeEmpty("её прямо сейчас смотрят");
    }

    [Fact]
    public void Clearing_the_cache_removes_everything()
    {
        var entries = new[] { Entry("a", 10, 1), Entry("b", 10, 0) };

        ProxyCachePolicy.SelectForDeletion(entries, 0, TimeSpan.Zero, Now).Should().HaveCount(2);
    }
}
