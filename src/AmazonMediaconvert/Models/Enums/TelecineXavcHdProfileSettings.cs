using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Ignore this setting unless you set Frame rate (framerateNumerator divided by framerateDenominator) to 29.970. If your input framerate is 23.976, choose Hard. Otherwise, keep the default value None. For more information, see https://docs.aws.amazon.com/mediaconvert/latest/ug/working-with-telecine-and-inverse-telecine.html.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TelecineXavcHdProfileSettings>))]
public sealed class TelecineXavcHdProfileSettings : OpenStringEnum<TelecineXavcHdProfileSettings>
{
    private TelecineXavcHdProfileSettings(string value) : base(value)
    {
    }

    public static readonly TelecineXavcHdProfileSettings None = new("NONE");

    public static readonly TelecineXavcHdProfileSettings Hard = new("HARD");

    public TResult Match<TResult>(Func<TResult> onNone, Func<TResult> onHard, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Hard => onHard(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onHard, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Hard) onHard();
        else otherwise(Value);
    }
}
