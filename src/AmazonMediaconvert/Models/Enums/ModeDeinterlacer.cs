using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Use Deinterlacer to choose how the service will do deinterlacing. Default is Deinterlace. - Deinterlace converts interlaced to progressive. - Inverse telecine converts Hard Telecine 29.97i to progressive 23.976p. - Adaptive auto-detects and converts to progressive.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ModeDeinterlacer>))]
public sealed class ModeDeinterlacer : OpenStringEnum<ModeDeinterlacer>
{
    private ModeDeinterlacer(string value) : base(value)
    {
    }

    public static readonly ModeDeinterlacer Deinterlace = new("DEINTERLACE");

    public static readonly ModeDeinterlacer InverseTelecine = new("INVERSE_TELECINE");

    public static readonly ModeDeinterlacer Adaptive = new("ADAPTIVE");

    public TResult Match<TResult>(Func<TResult> onDeinterlace,
        Func<TResult> onInverseTelecine,
        Func<TResult> onAdaptive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Deinterlace => onDeinterlace(),
            _ when this == InverseTelecine => onInverseTelecine(),
            _ when this == Adaptive => onAdaptive(),
            _ => otherwise(Value)
        };

    public void Match(Action onDeinterlace, Action onInverseTelecine, Action onAdaptive, Action<string> otherwise)
    {
        if (this == Deinterlace) onDeinterlace();
        else if (this == InverseTelecine) onInverseTelecine();
        else if (this == Adaptive) onAdaptive();
        else otherwise(Value);
    }
}
