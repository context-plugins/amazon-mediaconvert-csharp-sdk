using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify which outputs use this 3D LUT, according to their color space.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OutputColorSpace>))]
public sealed class OutputColorSpace : OpenStringEnum<OutputColorSpace>
{
    private OutputColorSpace(string value) : base(value)
    {
    }

    public static readonly OutputColorSpace Follow = new("FOLLOW");

    public static readonly OutputColorSpace Rec601 = new("REC_601");

    public static readonly OutputColorSpace Rec709 = new("REC_709");

    public static readonly OutputColorSpace Hdr10 = new("HDR10");

    public static readonly OutputColorSpace Hlg2020 = new("HLG_2020");

    public static readonly OutputColorSpace P3Dci = new("P3DCI");

    public static readonly OutputColorSpace P3D65Sdr = new("P3D65_SDR");

    public static readonly OutputColorSpace P3D65Hdr = new("P3D65_HDR");

    public TResult Match<TResult>(Func<TResult> onFollow,
        Func<TResult> onRec601,
        Func<TResult> onRec709,
        Func<TResult> onHdr10,
        Func<TResult> onHlg2020,
        Func<TResult> onP3Dci,
        Func<TResult> onP3D65Sdr,
        Func<TResult> onP3D65Hdr,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Follow => onFollow(),
            _ when this == Rec601 => onRec601(),
            _ when this == Rec709 => onRec709(),
            _ when this == Hdr10 => onHdr10(),
            _ when this == Hlg2020 => onHlg2020(),
            _ when this == P3Dci => onP3Dci(),
            _ when this == P3D65Sdr => onP3D65Sdr(),
            _ when this == P3D65Hdr => onP3D65Hdr(),
            _ => otherwise(Value)
        };

    public void Match(Action onFollow,
        Action onRec601,
        Action onRec709,
        Action onHdr10,
        Action onHlg2020,
        Action onP3Dci,
        Action onP3D65Sdr,
        Action onP3D65Hdr,
        Action<string> otherwise)
    {
        if (this == Follow) onFollow();
        else if (this == Rec601) onRec601();
        else if (this == Rec709) onRec709();
        else if (this == Hdr10) onHdr10();
        else if (this == Hlg2020) onHlg2020();
        else if (this == P3Dci) onP3Dci();
        else if (this == P3D65Sdr) onP3D65Sdr();
        else if (this == P3D65Hdr) onP3D65Hdr();
        else otherwise(Value);
    }
}
