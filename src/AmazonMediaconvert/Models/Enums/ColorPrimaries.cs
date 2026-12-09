using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// The color space primaries of the video track, defining the red, green, and blue color coordinates used for the video. This information helps ensure accurate color reproduction during playback and transcoding.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ColorPrimaries>))]
public sealed class ColorPrimaries : OpenStringEnum<ColorPrimaries>
{
    private ColorPrimaries(string value) : base(value)
    {
    }

    public static readonly ColorPrimaries Itu709 = new("ITU_709");

    public static readonly ColorPrimaries Unspecified = new("UNSPECIFIED");

    public static readonly ColorPrimaries Reserved = new("RESERVED");

    public static readonly ColorPrimaries Itu470M = new("ITU_470M");

    public static readonly ColorPrimaries Itu470Bg = new("ITU_470BG");

    public static readonly ColorPrimaries Smpte170M = new("SMPTE_170M");

    public static readonly ColorPrimaries Smpte240M = new("SMPTE_240M");

    public static readonly ColorPrimaries GenericFilm = new("GENERIC_FILM");

    public static readonly ColorPrimaries Itu2020 = new("ITU_2020");

    public static readonly ColorPrimaries Smpte4281 = new("SMPTE_428_1");

    public static readonly ColorPrimaries Smpte4312 = new("SMPTE_431_2");

    public static readonly ColorPrimaries SmpteEg4321 = new("SMPTE_EG_432_1");

    public static readonly ColorPrimaries Ipt = new("IPT");

    public static readonly ColorPrimaries Smpte2067Xyz = new("SMPTE_2067XYZ");

    public static readonly ColorPrimaries Ebu3213E = new("EBU_3213_E");

    public static readonly ColorPrimaries Last = new("LAST");

    public TResult Match<TResult>(Func<TResult> onItu709,
        Func<TResult> onUnspecified,
        Func<TResult> onReserved,
        Func<TResult> onItu470M,
        Func<TResult> onItu470Bg,
        Func<TResult> onSmpte170M,
        Func<TResult> onSmpte240M,
        Func<TResult> onGenericFilm,
        Func<TResult> onItu2020,
        Func<TResult> onSmpte4281,
        Func<TResult> onSmpte4312,
        Func<TResult> onSmpteEg4321,
        Func<TResult> onIpt,
        Func<TResult> onSmpte2067Xyz,
        Func<TResult> onEbu3213E,
        Func<TResult> onLast,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Itu709 => onItu709(),
            _ when this == Unspecified => onUnspecified(),
            _ when this == Reserved => onReserved(),
            _ when this == Itu470M => onItu470M(),
            _ when this == Itu470Bg => onItu470Bg(),
            _ when this == Smpte170M => onSmpte170M(),
            _ when this == Smpte240M => onSmpte240M(),
            _ when this == GenericFilm => onGenericFilm(),
            _ when this == Itu2020 => onItu2020(),
            _ when this == Smpte4281 => onSmpte4281(),
            _ when this == Smpte4312 => onSmpte4312(),
            _ when this == SmpteEg4321 => onSmpteEg4321(),
            _ when this == Ipt => onIpt(),
            _ when this == Smpte2067Xyz => onSmpte2067Xyz(),
            _ when this == Ebu3213E => onEbu3213E(),
            _ when this == Last => onLast(),
            _ => otherwise(Value)
        };

    public void Match(Action onItu709,
        Action onUnspecified,
        Action onReserved,
        Action onItu470M,
        Action onItu470Bg,
        Action onSmpte170M,
        Action onSmpte240M,
        Action onGenericFilm,
        Action onItu2020,
        Action onSmpte4281,
        Action onSmpte4312,
        Action onSmpteEg4321,
        Action onIpt,
        Action onSmpte2067Xyz,
        Action onEbu3213E,
        Action onLast,
        Action<string> otherwise)
    {
        if (this == Itu709) onItu709();
        else if (this == Unspecified) onUnspecified();
        else if (this == Reserved) onReserved();
        else if (this == Itu470M) onItu470M();
        else if (this == Itu470Bg) onItu470Bg();
        else if (this == Smpte170M) onSmpte170M();
        else if (this == Smpte240M) onSmpte240M();
        else if (this == GenericFilm) onGenericFilm();
        else if (this == Itu2020) onItu2020();
        else if (this == Smpte4281) onSmpte4281();
        else if (this == Smpte4312) onSmpte4312();
        else if (this == SmpteEg4321) onSmpteEg4321();
        else if (this == Ipt) onIpt();
        else if (this == Smpte2067Xyz) onSmpte2067Xyz();
        else if (this == Ebu3213E) onEbu3213E();
        else if (this == Last) onLast();
        else otherwise(Value);
    }
}
