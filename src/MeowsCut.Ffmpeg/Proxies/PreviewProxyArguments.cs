using MeowsCut.Ffmpeg.Arguments;

namespace MeowsCut.Ffmpeg.Proxies;

/// <summary>
/// Команда ffmpeg для копии под предпросмотр.
/// </summary>
/// <remarks>
/// Копия должна открываться любой Windows и весить как можно меньше:
/// H.264 8 бит 4:2:0 и AAC — то, что системный проигрыватель играет без
/// расширений. Высота не больше 720: панель просмотра крупнее не бывает,
/// а размер файла от этого падает в разы. Ключевой кадр каждую секунду —
/// иначе перемотка по копии тормозила бы так же, как по исходнику с GOP в 10 с.
/// Время не сдвигается: секунда копии — та же секунда исходника, поэтому
/// плееру не нужно ничего пересчитывать.
/// </remarks>
public static class PreviewProxyArguments
{
    /// <summary>Наибольшая высота кадра копии.</summary>
    public const int MaxHeight = 720;

    /// <param name="hardwareDecoding">
    /// Декодировать исходник видеокартой. Это не зависит от кодеков Windows
    /// из Store и ускоряет HEVC в разы; если не вышло — повтор без него.
    /// </param>
    public static IReadOnlyList<string> Build(string sourcePath, string outputPath, bool hardwareDecoding)
    {
        var builder = FfmpegArgumentBuilder.Create()
            .HideBanner()
            .OverwriteOutput()
            .NoStdin()
            .LogLevel("error")
            .ProgressToStdout();

        if (hardwareDecoding)
        {
            builder = builder.InputOption("-hwaccel", "auto");
        }

        return builder
            .Input(sourcePath)
            .Map("0:v:0")

            // Вопрос в конце: у ролика может не быть звука, и это не ошибка.
            .Map("0:a:0?")

            // Кавычки разбирает сам ffmpeg: запятая внутри min() иначе
            // разделила бы фильтры. Меньше 720 не растягиваем.
            .Option("-vf", $"scale=-2:'min({MaxHeight},ih)'")
            .VideoCodec("libx264")
            .Preset("veryfast")
            .Crf(26)
            .PixelFormat("yuv420p")
            .Option("-force_key_frames", "expr:gte(t,n_forced*1)")
            .AudioCodec("aac")
            .AudioBitrateKbps(128)
            .AudioChannels(2)
            .MovFlags("+faststart")

            // Пишется в .part: формат по расширению ffmpeg не угадает.
            .Format("mp4")
            .Output(outputPath)
            .Build();
    }
}
