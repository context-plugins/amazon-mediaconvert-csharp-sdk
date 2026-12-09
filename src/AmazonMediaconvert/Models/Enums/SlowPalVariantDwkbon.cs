using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Ignore this setting unless your input frame rate is 23.976 or 24 frames per second (fps). Enable slow PAL to create a 25 fps output by relabeling the video frames and resampling your audio. Note that enabling this setting will slightly reduce the duration of your video. Related settings: You must also set Framerate to 25.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SlowPalVariantDwkbon>))]
public sealed class SlowPalVariantDwkbon : OpenStringEnum<SlowPalVariantDwkbon>
{
    private SlowPalVariantDwkbon(string value) : base(value)
    {
    }

    public static readonly SlowPalVariantDwkbon Disabled = new("DISABLED");

    public static readonly SlowPalVariantDwkbon Enabled = new("ENABLED");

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
