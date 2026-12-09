using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Optional. Use this setting to have the service insert I-frames at scene changes that it automatically detects. For AV1, scene change detection is disabled by default. Choose Enabled to insert I-frames at detected scene changes, which can improve video quality. If this output uses QVBR, you can instead choose Transition detection for further video quality improvement. For more information about QVBR, see https://docs.aws.amazon.com/console/mediaconvert/cbr-vbr-qvbr.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SceneChangeDetect>))]
public sealed class SceneChangeDetect : OpenStringEnum<SceneChangeDetect>
{
    private SceneChangeDetect(string value) : base(value)
    {
    }

    public static readonly SceneChangeDetect Disabled = new("DISABLED");

    public static readonly SceneChangeDetect Enabled = new("ENABLED");

    public static readonly SceneChangeDetect TransitionDetection = new("TRANSITION_DETECTION");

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
