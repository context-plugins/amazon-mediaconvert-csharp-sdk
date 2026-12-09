using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Choose the Dolby dynamic range control (DRC) profile that MediaConvert uses when encoding the metadata in the Dolby stream for the RF operating mode. Default value: Film light Related setting: To have MediaConvert use the value you specify here, keep the default value, Custom for the setting Dynamic range control. Otherwise, MediaConvert ignores Dynamic range compression RF. For information about the Dolby DRC operating modes and profiles, see the Dynamic Range Control chapter of the Dolby Metadata Guide at https://developer.dolby.com/globalassets/professional/documents/dolby-metadata-guide.pd
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DynamicRangeCompressionRfEac3AtmosSettings>))]
public sealed class DynamicRangeCompressionRfEac3AtmosSettings : OpenStringEnum<DynamicRangeCompressionRfEac3AtmosSettings>
{
    private DynamicRangeCompressionRfEac3AtmosSettings(string value) : base(value)
    {
    }

    public static readonly DynamicRangeCompressionRfEac3AtmosSettings None = new("NONE");

    public static readonly DynamicRangeCompressionRfEac3AtmosSettings FilmStandard = new("FILM_STANDARD");

    public static readonly DynamicRangeCompressionRfEac3AtmosSettings FilmLight = new("FILM_LIGHT");

    public static readonly DynamicRangeCompressionRfEac3AtmosSettings MusicStandard = new("MUSIC_STANDARD");

    public static readonly DynamicRangeCompressionRfEac3AtmosSettings MusicLight = new("MUSIC_LIGHT");

    public static readonly DynamicRangeCompressionRfEac3AtmosSettings Speech = new("SPEECH");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onFilmStandard,
        Func<TResult> onFilmLight,
        Func<TResult> onMusicStandard,
        Func<TResult> onMusicLight,
        Func<TResult> onSpeech,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == FilmStandard => onFilmStandard(),
            _ when this == FilmLight => onFilmLight(),
            _ when this == MusicStandard => onMusicStandard(),
            _ when this == MusicLight => onMusicLight(),
            _ when this == Speech => onSpeech(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone,
        Action onFilmStandard,
        Action onFilmLight,
        Action onMusicStandard,
        Action onMusicLight,
        Action onSpeech,
        Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == FilmStandard) onFilmStandard();
        else if (this == FilmLight) onFilmLight();
        else if (this == MusicStandard) onMusicStandard();
        else if (this == MusicLight) onMusicLight();
        else if (this == Speech) onSpeech();
        else otherwise(Value);
    }
}
