using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify Sample Adaptive Offset (SAO) filter strength. Adaptive mode dynamically selects best strength based on content
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SampleAdaptiveOffsetFilterMode>))]
public sealed class SampleAdaptiveOffsetFilterMode : OpenStringEnum<SampleAdaptiveOffsetFilterMode>
{
    private SampleAdaptiveOffsetFilterMode(string value) : base(value)
    {
    }

    public static readonly SampleAdaptiveOffsetFilterMode Default = new("DEFAULT");

    public static readonly SampleAdaptiveOffsetFilterMode Adaptive = new("ADAPTIVE");

    public static readonly SampleAdaptiveOffsetFilterMode Off = new("OFF");

    public TResult Match<TResult>(Func<TResult> onDefault,
        Func<TResult> onAdaptive,
        Func<TResult> onOff,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == Adaptive => onAdaptive(),
            _ when this == Off => onOff(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onAdaptive, Action onOff, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == Adaptive) onAdaptive();
        else if (this == Off) onOff();
        else otherwise(Value);
    }
}
