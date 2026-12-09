using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Choose the Dolby Digital dynamic range control (DRC) profile that MediaConvert uses when encoding the metadata in the Dolby Digital stream for the line operating mode. Related setting: When you use this setting, MediaConvert ignores any value you provide for Dynamic range compression profile. For information about the Dolby Digital DRC operating modes and profiles, see the Dynamic Range Control chapter of the Dolby Metadata Guide at https://developer.dolby.com/globalassets/professional/documents/dolby-metadata-guide.pdf.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DynamicRangeCompressionLine>))]
public sealed class DynamicRangeCompressionLine : OpenStringEnum<DynamicRangeCompressionLine>
{
    private DynamicRangeCompressionLine(string value) : base(value)
    {
    }

    public static readonly DynamicRangeCompressionLine FilmStandard = new("FILM_STANDARD");

    public static readonly DynamicRangeCompressionLine FilmLight = new("FILM_LIGHT");

    public static readonly DynamicRangeCompressionLine MusicStandard = new("MUSIC_STANDARD");

    public static readonly DynamicRangeCompressionLine MusicLight = new("MUSIC_LIGHT");

    public static readonly DynamicRangeCompressionLine Speech = new("SPEECH");

    public static readonly DynamicRangeCompressionLine None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onFilmStandard,
        Func<TResult> onFilmLight,
        Func<TResult> onMusicStandard,
        Func<TResult> onMusicLight,
        Func<TResult> onSpeech,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FilmStandard => onFilmStandard(),
            _ when this == FilmLight => onFilmLight(),
            _ when this == MusicStandard => onMusicStandard(),
            _ when this == MusicLight => onMusicLight(),
            _ when this == Speech => onSpeech(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onFilmStandard,
        Action onFilmLight,
        Action onMusicStandard,
        Action onMusicLight,
        Action onSpeech,
        Action onNone,
        Action<string> otherwise)
    {
        if (this == FilmStandard) onFilmStandard();
        else if (this == FilmLight) onFilmLight();
        else if (this == MusicStandard) onMusicStandard();
        else if (this == MusicLight) onMusicLight();
        else if (this == Speech) onSpeech();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
