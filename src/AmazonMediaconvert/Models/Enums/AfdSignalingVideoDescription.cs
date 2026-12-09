using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// This setting only applies to H.264, H.265, and MPEG2 outputs. Use Insert AFD signaling to specify whether the service includes AFD values in the output video data and what those values are. * Choose None to remove all AFD values from this output. * Choose Fixed to ignore input AFD values and instead encode the value specified in the job. * Choose Auto to calculate output AFD values based on the input AFD scaler data.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AfdSignalingVideoDescription>))]
public sealed class AfdSignalingVideoDescription : OpenStringEnum<AfdSignalingVideoDescription>
{
    private AfdSignalingVideoDescription(string value) : base(value)
    {
    }

    public static readonly AfdSignalingVideoDescription None = new("NONE");

    public static readonly AfdSignalingVideoDescription Auto = new("AUTO");

    public static readonly AfdSignalingVideoDescription Fixed = new("FIXED");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onAuto,
        Func<TResult> onFixed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Auto => onAuto(),
            _ when this == Fixed => onFixed(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onAuto, Action onFixed, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Auto) onAuto();
        else if (this == Fixed) onFixed();
        else otherwise(Value);
    }
}
