using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the color space you want for this output. The service supports conversion between HDR formats, between SDR formats, from SDR to HDR, and from HDR to SDR. SDR to HDR conversion doesn't upgrade the dynamic range. The converted video has an HDR format, but visually appears the same as an unconverted output. HDR to SDR conversion uses tone mapping to approximate the outcome of manually regrading from HDR to SDR. When you specify an output color space, MediaConvert uses the following color space metadata, which includes color primaries, transfer characteristics, and matrix coefficients: * H
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ColorSpaceConversion>))]
public sealed class ColorSpaceConversion : OpenStringEnum<ColorSpaceConversion>
{
    private ColorSpaceConversion(string value) : base(value)
    {
    }

    public static readonly ColorSpaceConversion None = new("NONE");

    public static readonly ColorSpaceConversion Force601 = new("FORCE_601");

    public static readonly ColorSpaceConversion Force709 = new("FORCE_709");

    public static readonly ColorSpaceConversion ForceHdr10 = new("FORCE_HDR10");

    public static readonly ColorSpaceConversion ForceHlg2020 = new("FORCE_HLG_2020");

    public static readonly ColorSpaceConversion ForceP3Dci = new("FORCE_P3DCI");

    public static readonly ColorSpaceConversion ForceP3D65Sdr = new("FORCE_P3D65_SDR");

    public static readonly ColorSpaceConversion ForceP3D65Hdr = new("FORCE_P3D65_HDR");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onForce601,
        Func<TResult> onForce709,
        Func<TResult> onForceHdr10,
        Func<TResult> onForceHlg2020,
        Func<TResult> onForceP3Dci,
        Func<TResult> onForceP3D65Sdr,
        Func<TResult> onForceP3D65Hdr,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Force601 => onForce601(),
            _ when this == Force709 => onForce709(),
            _ when this == ForceHdr10 => onForceHdr10(),
            _ when this == ForceHlg2020 => onForceHlg2020(),
            _ when this == ForceP3Dci => onForceP3Dci(),
            _ when this == ForceP3D65Sdr => onForceP3D65Sdr(),
            _ when this == ForceP3D65Hdr => onForceP3D65Hdr(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone,
        Action onForce601,
        Action onForce709,
        Action onForceHdr10,
        Action onForceHlg2020,
        Action onForceP3Dci,
        Action onForceP3D65Sdr,
        Action onForceP3D65Hdr,
        Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Force601) onForce601();
        else if (this == Force709) onForce709();
        else if (this == ForceHdr10) onForceHdr10();
        else if (this == ForceHlg2020) onForceHlg2020();
        else if (this == ForceP3Dci) onForceP3Dci();
        else if (this == ForceP3D65Sdr) onForceP3D65Sdr();
        else if (this == ForceP3D65Hdr) onForceP3D65Hdr();
        else otherwise(Value);
    }
}
