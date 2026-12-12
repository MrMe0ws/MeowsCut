using System.Security.Cryptography;
using System.Text;

namespace MeowsCut.Ffmpeg.Proxies;

/// <summary>
/// Короткий ключ исходника для имён в кэше.
/// </summary>
/// <remarks>
/// Учитывает не только путь, но и размер с датой изменения: перезаписанный файл
/// не должен показывать старые кадры и играть старую копию.
/// </remarks>
public static class SourceFingerprint
{
    public static string Of(string sourcePath)
    {
        var info = new FileInfo(sourcePath);
        var key = $"{sourcePath}|{info.Length}|{info.LastWriteTimeUtc.Ticks}";

        return Convert.ToHexString(SHA1.HashData(Encoding.UTF8.GetBytes(key)))[..16];
    }
}
