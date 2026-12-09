using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the XAVC profile for this output. For more information, see the Sony documentation at https://www.xavc-info.org/. Note that when you choose XAVC_HD_INTRA_CBG, MediaConvert supports interlaced outputs only when they are top field first and your output frame rate is 25 or 29.97 fps.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProfileXavcSettings>))]
public sealed class ProfileXavcSettings : OpenStringEnum<ProfileXavcSettings>
{
    private ProfileXavcSettings(string value) : base(value)
    {
    }

    public static readonly ProfileXavcSettings XavcHdIntraCbg = new("XAVC_HD_INTRA_CBG");

    public static readonly ProfileXavcSettings Xavc4KIntraCbg = new("XAVC_4K_INTRA_CBG");

    public static readonly ProfileXavcSettings Xavc4KIntraVbr = new("XAVC_4K_INTRA_VBR");

    public static readonly ProfileXavcSettings XavcHd = new("XAVC_HD");

    public static readonly ProfileXavcSettings Xavc4K = new("XAVC_4K");

    public TResult Match<TResult>(Func<TResult> onXavcHdIntraCbg,
        Func<TResult> onXavc4KIntraCbg,
        Func<TResult> onXavc4KIntraVbr,
        Func<TResult> onXavcHd,
        Func<TResult> onXavc4K,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == XavcHdIntraCbg => onXavcHdIntraCbg(),
            _ when this == Xavc4KIntraCbg => onXavc4KIntraCbg(),
            _ when this == Xavc4KIntraVbr => onXavc4KIntraVbr(),
            _ when this == XavcHd => onXavcHd(),
            _ when this == Xavc4K => onXavc4K(),
            _ => otherwise(Value)
        };

    public void Match(Action onXavcHdIntraCbg,
        Action onXavc4KIntraCbg,
        Action onXavc4KIntraVbr,
        Action onXavcHd,
        Action onXavc4K,
        Action<string> otherwise)
    {
        if (this == XavcHdIntraCbg) onXavcHdIntraCbg();
        else if (this == Xavc4KIntraCbg) onXavc4KIntraCbg();
        else if (this == Xavc4KIntraVbr) onXavc4KIntraVbr();
        else if (this == XavcHd) onXavcHd();
        else if (this == Xavc4K) onXavc4K();
        else otherwise(Value);
    }
}
