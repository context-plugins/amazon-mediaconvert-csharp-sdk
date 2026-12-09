using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// When you want to add Dolby dynamic range compression (DRC) signaling to your output stream, we recommend that you use the mode-specific settings instead of Dynamic range compression profile. The mode-specific settings are Dynamic range compression profile, line mode and Dynamic range compression profile, RF mode. Note that when you specify values for all three settings, MediaConvert ignores the value of this setting in favor of the mode-specific settings. If you do use this setting instead of the mode-specific settings, choose None to leave out DRC signaling. Keep the default Film standard to
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DynamicRangeCompressionProfile>))]
public sealed class DynamicRangeCompressionProfile : OpenStringEnum<DynamicRangeCompressionProfile>
{
    private DynamicRangeCompressionProfile(string value) : base(value)
    {
    }

    public static readonly DynamicRangeCompressionProfile FilmStandard = new("FILM_STANDARD");

    public static readonly DynamicRangeCompressionProfile None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onFilmStandard,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FilmStandard => onFilmStandard(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onFilmStandard, Action onNone, Action<string> otherwise)
    {
        if (this == FilmStandard) onFilmStandard();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
