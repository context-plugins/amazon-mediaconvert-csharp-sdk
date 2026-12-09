using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Choose the Dolby AC-4 dynamic range control (DRC) profile that MediaConvert uses when encoding the metadata in the Dolby AC-4 stream for the specified decoder mode. For information about the Dolby AC-4 DRC profiles, see the Dolby AC-4 specification.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DynamicRangeCompressionPortableHeadphones>))]
public sealed class DynamicRangeCompressionPortableHeadphones : OpenStringEnum<DynamicRangeCompressionPortableHeadphones>
{
    private DynamicRangeCompressionPortableHeadphones(string value) : base(value)
    {
    }

    public static readonly DynamicRangeCompressionPortableHeadphones None = new("NONE");

    public static readonly DynamicRangeCompressionPortableHeadphones FilmStandard = new("FILM_STANDARD");

    public static readonly DynamicRangeCompressionPortableHeadphones FilmLight = new("FILM_LIGHT");

    public static readonly DynamicRangeCompressionPortableHeadphones MusicStandard = new("MUSIC_STANDARD");

    public static readonly DynamicRangeCompressionPortableHeadphones MusicLight = new("MUSIC_LIGHT");

    public static readonly DynamicRangeCompressionPortableHeadphones Speech = new("SPEECH");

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
