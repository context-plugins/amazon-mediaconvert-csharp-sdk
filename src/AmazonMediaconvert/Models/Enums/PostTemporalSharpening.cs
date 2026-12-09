using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// When you set Noise reducer to Temporal, the bandwidth and sharpness of your output is reduced. You can optionally use Post temporal sharpening to apply sharpening to the edges of your output. Note that Post temporal sharpening will also make the bandwidth reduction from the Noise reducer smaller. The default behavior, Auto, allows the transcoder to determine whether to apply sharpening, depending on your input type and quality. When you set Post temporal sharpening to Enabled, specify how much sharpening is applied using Post temporal sharpening strength. Set Post temporal sharpening to Disabl
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PostTemporalSharpening>))]
public sealed class PostTemporalSharpening : OpenStringEnum<PostTemporalSharpening>
{
    private PostTemporalSharpening(string value) : base(value)
    {
    }

    public static readonly PostTemporalSharpening Disabled = new("DISABLED");

    public static readonly PostTemporalSharpening Enabled = new("ENABLED");

    public static readonly PostTemporalSharpening Auto = new("AUTO");

    public TResult Match<TResult>(Func<TResult> onDisabled,
        Func<TResult> onEnabled,
        Func<TResult> onAuto,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disabled => onDisabled(),
            _ when this == Enabled => onEnabled(),
            _ when this == Auto => onAuto(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisabled, Action onEnabled, Action onAuto, Action<string> otherwise)
    {
        if (this == Disabled) onDisabled();
        else if (this == Enabled) onEnabled();
        else if (this == Auto) onAuto();
        else otherwise(Value);
    }
}
