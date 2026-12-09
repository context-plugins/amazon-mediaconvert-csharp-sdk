using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// The type of track: video, audio, or data.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TrackType>))]
public sealed class TrackType : OpenStringEnum<TrackType>
{
    private TrackType(string value) : base(value)
    {
    }

    public static readonly TrackType Video = new("video");

    public static readonly TrackType Audio = new("audio");

    public static readonly TrackType Data = new("data");

    public TResult Match<TResult>(Func<TResult> onVideo,
        Func<TResult> onAudio,
        Func<TResult> onData,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Video => onVideo(),
            _ when this == Audio => onAudio(),
            _ when this == Data => onData(),
            _ => otherwise(Value)
        };

    public void Match(Action onVideo, Action onAudio, Action onData, Action<string> otherwise)
    {
        if (this == Video) onVideo();
        else if (this == Audio) onAudio();
        else if (this == Data) onData();
        else otherwise(Value);
    }
}
