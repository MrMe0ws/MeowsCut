namespace MeowsCut.Core.Abstractions;

/// <summary>
/// Лёгкие копии исходников для предпросмотра (прокси).
/// </summary>
/// <remarks>
/// Предпросмотр играет системный проигрыватель (ADR-14), а он открывает только то,
/// что умеет сама Windows: HEVC без расширения из Store, AV1, ProRes ему не по зубам.
/// Для таких файлов ffmpeg делает копию в H.264 — её система откроет всегда.
/// Копия только для просмотра: экспорт по-прежнему берёт оригинал (ADR-54).
/// </remarks>
public interface IPreviewProxyService
{
    /// <summary>
    /// Готовая копия для файла или null, если её нет. Найденная копия считается
    /// использованной: при чистке кэша она уходит последней.
    /// </summary>
    string? FindReady(string sourcePath);

    /// <summary>
    /// Делает копию и возвращает путь к ней. Повторный запрос того же файла, пока
    /// копия готовится, ждёт ту же работу, а не запускает вторую.
    /// </summary>
    /// <param name="duration">Длительность исходника — для процента готовности.</param>
    /// <param name="progress">Готовность от 0 до 1.</param>
    Task<string> CreateAsync(
        string sourcePath,
        TimeSpan duration,
        IProgress<double>? progress,
        CancellationToken cancellationToken);

    /// <summary>
    /// Удаляет копии, которыми не пользовались дольше <paramref name="maxAge"/>, и самые
    /// давние сверх <paramref name="limitBytes"/>. Открытые сейчас файлы остаются.
    /// </summary>
    void TrimCache(long limitBytes, TimeSpan maxAge);
}
