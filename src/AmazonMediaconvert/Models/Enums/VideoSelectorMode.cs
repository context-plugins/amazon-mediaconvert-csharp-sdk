using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// AUTO will select the highest bitrate input in the video selector source. REMUX_ALL will passthrough all the selected streams in the video selector source. When selecting streams from multiple renditions (i.e. using Stream video selector type): REMUX_ALL will only remux all streams selected, and AUTO will use the highest bitrate video stream among the selected streams as source.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VideoSelectorMode>))]
public sealed class VideoSelectorMode : OpenStringEnum<VideoSelectorMode>
{
    private VideoSelectorMode(string value) : base(value)
    {
    }

    public static readonly VideoSelectorMode Auto = new("AUTO");

    public static readonly VideoSelectorMode RemuxAll = new("REMUX_ALL");

    public TResult Match<TResult>(Func<TResult> onAuto, Func<TResult> onRemuxAll, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Auto => onAuto(),
            _ when this == RemuxAll => onRemuxAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onAuto, Action onRemuxAll, Action<string> otherwise)
    {
        if (this == Auto) onAuto();
        else if (this == RemuxAll) onRemuxAll();
        else otherwise(Value);
    }
}
