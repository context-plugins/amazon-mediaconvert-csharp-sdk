using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// The color space matrix coefficients of the video track, defining how RGB color values are converted to and from YUV color space. This affects color accuracy during encoding and decoding processes.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MatrixCoefficients>))]
public sealed class MatrixCoefficients : OpenStringEnum<MatrixCoefficients>
{
    private MatrixCoefficients(string value) : base(value)
    {
    }

    public static readonly MatrixCoefficients Rgb = new("RGB");

    public static readonly MatrixCoefficients Itu709 = new("ITU_709");

    public static readonly MatrixCoefficients Unspecified = new("UNSPECIFIED");

    public static readonly MatrixCoefficients Reserved = new("RESERVED");

    public static readonly MatrixCoefficients Fcc = new("FCC");

    public static readonly MatrixCoefficients Itu470Bg = new("ITU_470BG");

    public static readonly MatrixCoefficients Smpte170M = new("SMPTE_170M");

    public static readonly MatrixCoefficients Smpte240M = new("SMPTE_240M");

    public static readonly MatrixCoefficients YCgCo = new("YCgCo");

    public static readonly MatrixCoefficients Itu2020Ncl = new("ITU_2020_NCL");

    public static readonly MatrixCoefficients Itu2020Cl = new("ITU_2020_CL");

    public static readonly MatrixCoefficients Smpte2085 = new("SMPTE_2085");

    public static readonly MatrixCoefficients CdNcl = new("CD_NCL");

    public static readonly MatrixCoefficients CdCl = new("CD_CL");

    public static readonly MatrixCoefficients Itu2100ICtCp = new("ITU_2100ICtCp");

    public static readonly MatrixCoefficients Ipt = new("IPT");

    public static readonly MatrixCoefficients Ebu3213 = new("EBU3213");

    public static readonly MatrixCoefficients Last = new("LAST");

    public TResult Match<TResult>(Func<TResult> onRgb,
        Func<TResult> onItu709,
        Func<TResult> onUnspecified,
        Func<TResult> onReserved,
        Func<TResult> onFcc,
        Func<TResult> onItu470Bg,
        Func<TResult> onSmpte170M,
        Func<TResult> onSmpte240M,
        Func<TResult> onYCgCo,
        Func<TResult> onItu2020Ncl,
        Func<TResult> onItu2020Cl,
        Func<TResult> onSmpte2085,
        Func<TResult> onCdNcl,
        Func<TResult> onCdCl,
        Func<TResult> onItu2100ICtCp,
        Func<TResult> onIpt,
        Func<TResult> onEbu3213,
        Func<TResult> onLast,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Rgb => onRgb(),
            _ when this == Itu709 => onItu709(),
            _ when this == Unspecified => onUnspecified(),
            _ when this == Reserved => onReserved(),
            _ when this == Fcc => onFcc(),
            _ when this == Itu470Bg => onItu470Bg(),
            _ when this == Smpte170M => onSmpte170M(),
            _ when this == Smpte240M => onSmpte240M(),
            _ when this == YCgCo => onYCgCo(),
            _ when this == Itu2020Ncl => onItu2020Ncl(),
            _ when this == Itu2020Cl => onItu2020Cl(),
            _ when this == Smpte2085 => onSmpte2085(),
            _ when this == CdNcl => onCdNcl(),
            _ when this == CdCl => onCdCl(),
            _ when this == Itu2100ICtCp => onItu2100ICtCp(),
            _ when this == Ipt => onIpt(),
            _ when this == Ebu3213 => onEbu3213(),
            _ when this == Last => onLast(),
            _ => otherwise(Value)
        };

    public void Match(Action onRgb,
        Action onItu709,
        Action onUnspecified,
        Action onReserved,
        Action onFcc,
        Action onItu470Bg,
        Action onSmpte170M,
        Action onSmpte240M,
        Action onYCgCo,
        Action onItu2020Ncl,
        Action onItu2020Cl,
        Action onSmpte2085,
        Action onCdNcl,
        Action onCdCl,
        Action onItu2100ICtCp,
        Action onIpt,
        Action onEbu3213,
        Action onLast,
        Action<string> otherwise)
    {
        if (this == Rgb) onRgb();
        else if (this == Itu709) onItu709();
        else if (this == Unspecified) onUnspecified();
        else if (this == Reserved) onReserved();
        else if (this == Fcc) onFcc();
        else if (this == Itu470Bg) onItu470Bg();
        else if (this == Smpte170M) onSmpte170M();
        else if (this == Smpte240M) onSmpte240M();
        else if (this == YCgCo) onYCgCo();
        else if (this == Itu2020Ncl) onItu2020Ncl();
        else if (this == Itu2020Cl) onItu2020Cl();
        else if (this == Smpte2085) onSmpte2085();
        else if (this == CdNcl) onCdNcl();
        else if (this == CdCl) onCdCl();
        else if (this == Itu2100ICtCp) onItu2100ICtCp();
        else if (this == Ipt) onIpt();
        else if (this == Ebu3213) onEbu3213();
        else if (this == Last) onLast();
        else otherwise(Value);
    }
}
