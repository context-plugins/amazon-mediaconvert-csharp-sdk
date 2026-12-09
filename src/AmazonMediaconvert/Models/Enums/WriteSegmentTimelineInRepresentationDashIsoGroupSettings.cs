using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// If you get an HTTP error in the 400 range when you play back your DASH output, enable this setting and run your transcoding job again. When you enable this setting, the service writes precise segment durations in the DASH manifest. The segment duration information appears inside the SegmentTimeline element, inside SegmentTemplate at the Representation level. When you don't enable this setting, the service writes approximate segment durations in your DASH manifest.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<WriteSegmentTimelineInRepresentationDashIsoGroupSettings>))]
public sealed class WriteSegmentTimelineInRepresentationDashIsoGroupSettings : OpenStringEnum<WriteSegmentTimelineInRepresentationDashIsoGroupSettings>
{
    private WriteSegmentTimelineInRepresentationDashIsoGroupSettings(string value) : base(value)
    {
    }

    public static readonly WriteSegmentTimelineInRepresentationDashIsoGroupSettings Enabled = new("ENABLED");

    public static readonly WriteSegmentTimelineInRepresentationDashIsoGroupSettings Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
