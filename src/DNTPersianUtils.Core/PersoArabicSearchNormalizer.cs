namespace DNTPersianUtils.Core;

/// <summary>
///     Creates search keys for Persian text that may contain selected Kurdish script variants.
/// </summary>
public static class PersoArabicSearchNormalizer
{
    /// <summary>
    ///     Maps Kurdish Arabic Letter Ae (U+06D5) to Arabic Letter Heh (U+0647), then applies
    ///     the library's Ye/Ke normalization. This lossy mapping is intended for search keys only.
    /// </summary>
    /// <param name="text">Text to normalize.</param>
    /// <returns>A search key with the supported Perso-Arabic variants normalized.</returns>
    /// <remarks>
    ///     Apply the same normalization to indexed text and search queries. Do not use the result
    ///     as display text or as a transliteration; other script-specific distinctions are preserved.
    /// </remarks>
    public static string NormalizePersoArabicSearchText(this string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return string.Empty;
        }

        return text.Replace('\u06D5', '\u0647').ApplyCorrectYeKe();
    }
}
