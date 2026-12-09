using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// If your input video has accurate color space metadata, or if you don't know about color space: Keep the default value, Follow. MediaConvert will automatically detect your input color space. If your input video has metadata indicating the wrong color space, or has missing metadata: Specify the accurate color space here. If your input video is HDR 10 and the SMPTE ST 2086 Mastering Display Color Volume static metadata isn't present in your video stream, or if that metadata is present but not accurate: Choose Force HDR 10. Specify correct values in the input HDR 10 metadata settings. For more inf
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ColorSpace>))]
public sealed class ColorSpace : OpenStringEnum<ColorSpace>
{
    private ColorSpace(string value) : base(value)
    {
    }

    public static readonly ColorSpace Follow = new("FOLLOW");

    public static readonly ColorSpace Rec601 = new("REC_601");

    public static readonly ColorSpace Rec709 = new("REC_709");

    public static readonly ColorSpace Hdr10 = new("HDR10");

    public static readonly ColorSpace Hlg2020 = new("HLG_2020");

    public static readonly ColorSpace P3Dci = new("P3DCI");

    public static readonly ColorSpace P3D65Sdr = new("P3D65_SDR");

    public static readonly ColorSpace P3D65Hdr = new("P3D65_HDR");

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
