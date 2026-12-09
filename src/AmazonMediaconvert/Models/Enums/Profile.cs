using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the MXF profile, also called shim, for this output. To automatically select a profile according to your output video codec and resolution, leave blank. For a list of codecs supported with each MXF profile, see https://docs.aws.amazon.com/mediaconvert/latest/ug/codecs-supported-with-each-mxf-profile.html. For more information about the automatic selection behavior, see https://docs.aws.amazon.com/mediaconvert/latest/ug/default-automatic-selection-of-mxf-profiles.html.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Profile>))]
public sealed class Profile : OpenStringEnum<Profile>
{
    private Profile(string value) : base(value)
    {
    }

    public static readonly Profile D10 = new("D_10");

    public static readonly Profile Xdcam = new("XDCAM");

    public static readonly Profile Op1A = new("OP1A");

    public static readonly Profile Xavc = new("XAVC");

    public static readonly Profile XdcamRdd9 = new("XDCAM_RDD9");

    public TResult Match<TResult>(Func<TResult> onD10,
        Func<TResult> onXdcam,
        Func<TResult> onOp1A,
        Func<TResult> onXavc,
        Func<TResult> onXdcamRdd9,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == D10 => onD10(),
            _ when this == Xdcam => onXdcam(),
            _ when this == Op1A => onOp1A(),
            _ when this == Xavc => onXavc(),
            _ when this == XdcamRdd9 => onXdcamRdd9(),
            _ => otherwise(Value)
        };

    public void Match(Action onD10,
        Action onXdcam,
        Action onOp1A,
        Action onXavc,
        Action onXdcamRdd9,
        Action<string> otherwise)
    {
        if (this == D10) onD10();
        else if (this == Xdcam) onXdcam();
        else if (this == Op1A) onOp1A();
        else if (this == Xavc) onXavc();
        else if (this == XdcamRdd9) onXdcamRdd9();
        else otherwise(Value);
    }
}
