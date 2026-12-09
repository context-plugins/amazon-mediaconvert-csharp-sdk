using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// If you select ALIGN_TO_VIDEO, MediaConvert writes captions and data packets with Presentation Timestamp (PTS) values greater than or equal to the first video packet PTS (MediaConvert drops captions and data packets with lesser PTS values). Keep the default value to allow all PTS values.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataPtsControl>))]
public sealed class DataPtsControl : OpenStringEnum<DataPtsControl>
{
    private DataPtsControl(string value) : base(value)
    {
    }

    public static readonly DataPtsControl Auto = new("AUTO");

    public static readonly DataPtsControl AlignToVideo = new("ALIGN_TO_VIDEO");

    public TResult Match<TResult>(Func<TResult> onAuto,
        Func<TResult> onAlignToVideo,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Auto => onAuto(),
            _ when this == AlignToVideo => onAlignToVideo(),
            _ => otherwise(Value)
        };

    public void Match(Action onAuto, Action onAlignToVideo, Action<string> otherwise)
    {
        if (this == Auto) onAuto();
        else if (this == AlignToVideo) onAlignToVideo();
        else otherwise(Value);
    }
}
