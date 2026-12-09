using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// When you have a progressive segmented frame (PsF) input, use this setting to flag the input as PsF. MediaConvert doesn't automatically detect PsF. Therefore, flagging your input as PsF results in better preservation of video quality when you do deinterlacing and frame rate conversion. If you don't specify, the default value is Auto. Auto is the correct setting for all inputs that are not PsF. Don't set this value to PsF when your input is interlaced. Doing so creates horizontal interlacing artifacts.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InputScanType>))]
public sealed class InputScanType : OpenStringEnum<InputScanType>
{
    private InputScanType(string value) : base(value)
    {
    }

    public static readonly InputScanType Auto = new("AUTO");

    public static readonly InputScanType Psf = new("PSF");

    public TResult Match<TResult>(Func<TResult> onAuto, Func<TResult> onPsf, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Auto => onAuto(),
            _ when this == Psf => onPsf(),
            _ => otherwise(Value)
        };

    public void Match(Action onAuto, Action onPsf, Action<string> otherwise)
    {
        if (this == Auto) onAuto();
        else if (this == Psf) onPsf();
        else otherwise(Value);
    }
}
