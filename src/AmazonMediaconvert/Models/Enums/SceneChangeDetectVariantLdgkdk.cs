using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Enable this setting to insert I-frames at scene changes that the service automatically detects. This improves video quality and is enabled by default. If this output uses QVBR, choose Transition detection for further video quality improvement. For more information about QVBR, see https://docs.aws.amazon.com/console/mediaconvert/cbr-vbr-qvbr.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SceneChangeDetectVariantLdgkdk>))]
public sealed class SceneChangeDetectVariantLdgkdk : OpenStringEnum<SceneChangeDetectVariantLdgkdk>
{
    private SceneChangeDetectVariantLdgkdk(string value) : base(value)
    {
    }

    public static readonly SceneChangeDetectVariantLdgkdk Disabled = new("DISABLED");

    public static readonly SceneChangeDetectVariantLdgkdk Enabled = new("ENABLED");

    public static readonly SceneChangeDetectVariantLdgkdk TransitionDetection = new("TRANSITION_DETECTION");

    public TResult Match<TResult>(Func<TResult> onDisabled,
        Func<TResult> onEnabled,
        Func<TResult> onTransitionDetection,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disabled => onDisabled(),
            _ when this == Enabled => onEnabled(),
            _ when this == TransitionDetection => onTransitionDetection(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisabled, Action onEnabled, Action onTransitionDetection, Action<string> otherwise)
    {
        if (this == Disabled) onDisabled();
        else if (this == Enabled) onEnabled();
        else if (this == TransitionDetection) onTransitionDetection();
        else otherwise(Value);
    }
}
