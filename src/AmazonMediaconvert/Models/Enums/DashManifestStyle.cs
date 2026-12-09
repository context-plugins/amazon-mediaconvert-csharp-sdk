using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify how MediaConvert writes SegmentTimeline in your output DASH manifest. To write a SegmentTimeline for outputs that you also specify a Name modifier for: Keep the default value, Basic. Note that if you do not specify a name modifier for an output, MediaConvert will not write a SegmentTimeline for it. To write a common SegmentTimeline in the video AdaptationSet: Choose Compact. Note that MediaConvert will still write a SegmentTimeline in any Representation that does not share a common timeline. To write a video AdaptationSet for each different output framerate, and a common SegmentTimelin
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DashManifestStyle>))]
public sealed class DashManifestStyle : OpenStringEnum<DashManifestStyle>
{
    private DashManifestStyle(string value) : base(value)
    {
    }

    public static readonly DashManifestStyle Basic = new("BASIC");

    public static readonly DashManifestStyle Compact = new("COMPACT");

    public static readonly DashManifestStyle Distinct = new("DISTINCT");

    public static readonly DashManifestStyle Full = new("FULL");

    public TResult Match<TResult>(Func<TResult> onBasic,
        Func<TResult> onCompact,
        Func<TResult> onDistinct,
        Func<TResult> onFull,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Basic => onBasic(),
            _ when this == Compact => onCompact(),
            _ when this == Distinct => onDistinct(),
            _ when this == Full => onFull(),
            _ => otherwise(Value)
        };

    public void Match(Action onBasic, Action onCompact, Action onDistinct, Action onFull, Action<string> otherwise)
    {
        if (this == Basic) onBasic();
        else if (this == Compact) onCompact();
        else if (this == Distinct) onDistinct();
        else if (this == Full) onFull();
        else otherwise(Value);
    }
}
