using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Choose how MediaConvert handles start and end times for input clipping with video passthrough. Your input video codec must be H.264 or H.265 to use IFRAME. To clip at the nearest IDR-frame: Choose Nearest IDR. If an IDR-frame is not found at the frame that you specify, MediaConvert uses the next compatible IDR-frame. Note that your output may be shorter than your input clip duration. To clip at the nearest I-frame: Choose Nearest I-frame. If an I-frame is not found at the frame that you specify, MediaConvert uses the next compatible I-frame. Note that your output may be shorter than your input
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FrameControl>))]
public sealed class FrameControl : OpenStringEnum<FrameControl>
{
    private FrameControl(string value) : base(value)
    {
    }

    public static readonly FrameControl NearestIdrframe = new("NEAREST_IDRFRAME");

    public static readonly FrameControl NearestIframe = new("NEAREST_IFRAME");

    public TResult Match<TResult>(Func<TResult> onNearestIdrframe,
        Func<TResult> onNearestIframe,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NearestIdrframe => onNearestIdrframe(),
            _ when this == NearestIframe => onNearestIframe(),
            _ => otherwise(Value)
        };

    public void Match(Action onNearestIdrframe, Action onNearestIframe, Action<string> otherwise)
    {
        if (this == NearestIdrframe) onNearestIdrframe();
        else if (this == NearestIframe) onNearestIframe();
        else otherwise(Value);
    }
}
