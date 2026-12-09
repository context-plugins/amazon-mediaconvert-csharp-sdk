using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Enable this setting to insert I-frames at scene changes that the service automatically detects. This improves video quality and is enabled by default.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SceneChangeDetectMpeg2Settings>))]
public sealed class SceneChangeDetectMpeg2Settings : OpenStringEnum<SceneChangeDetectMpeg2Settings>
{
    private SceneChangeDetectMpeg2Settings(string value) : base(value)
    {
    }

    public static readonly SceneChangeDetectMpeg2Settings Disabled = new("DISABLED");

    public static readonly SceneChangeDetectMpeg2Settings Enabled = new("ENABLED");

    public TResult Match<TResult>(Func<TResult> onDisabled, Func<TResult> onEnabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disabled => onDisabled(),
            _ when this == Enabled => onEnabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisabled, Action onEnabled, Action<string> otherwise)
    {
        if (this == Disabled) onDisabled();
        else if (this == Enabled) onEnabled();
        else otherwise(Value);
    }
}
