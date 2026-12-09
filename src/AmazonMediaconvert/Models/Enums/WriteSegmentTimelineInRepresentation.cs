using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// When you enable Precise segment duration in DASH manifests, your DASH manifest shows precise segment durations. The segment duration information appears inside the SegmentTimeline element, inside SegmentTemplate at the Representation level. When this feature isn't enabled, the segment durations in your DASH manifest are approximate. The segment duration information appears in the duration attribute of the SegmentTemplate element.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<WriteSegmentTimelineInRepresentation>))]
public sealed class WriteSegmentTimelineInRepresentation : OpenStringEnum<WriteSegmentTimelineInRepresentation>
{
    private WriteSegmentTimelineInRepresentation(string value) : base(value)
    {
    }

    public static readonly WriteSegmentTimelineInRepresentation Enabled = new("ENABLED");

    public static readonly WriteSegmentTimelineInRepresentation Disabled = new("DISABLED");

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
