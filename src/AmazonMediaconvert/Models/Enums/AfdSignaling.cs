using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Optional. When you have AFD signaling set up in your output video stream, use this setting to choose whether to also include it in the MXF wrapper. Choose Don't copy to exclude AFD signaling from the MXF wrapper. Choose Copy from video stream to copy the AFD values from the video stream for this output to the MXF wrapper. Regardless of which option you choose, the AFD values remain in the video stream. Related settings: To set up your output to include or exclude AFD values, see AfdSignaling, under VideoDescription. On the console, find AFD signaling under the output's video encoding settings.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AfdSignaling>))]
public sealed class AfdSignaling : OpenStringEnum<AfdSignaling>
{
    private AfdSignaling(string value) : base(value)
    {
    }

    public static readonly AfdSignaling NoCopy = new("NO_COPY");

    public static readonly AfdSignaling CopyFromVideo = new("COPY_FROM_VIDEO");

    public TResult Match<TResult>(Func<TResult> onNoCopy,
        Func<TResult> onCopyFromVideo,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NoCopy => onNoCopy(),
            _ when this == CopyFromVideo => onCopyFromVideo(),
            _ => otherwise(Value)
        };

    public void Match(Action onNoCopy, Action onCopyFromVideo, Action<string> otherwise)
    {
        if (this == NoCopy) onNoCopy();
        else if (this == CopyFromVideo) onCopyFromVideo();
        else otherwise(Value);
    }
}
