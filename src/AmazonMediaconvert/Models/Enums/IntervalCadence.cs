using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// The cadence MediaConvert follows for generating thumbnails. If set to FOLLOW_IFRAME, MediaConvert generates thumbnails for each IDR frame in the output (matching the GOP cadence). If set to FOLLOW_CUSTOM, MediaConvert generates thumbnails according to the interval you specify in thumbnailInterval. If set to FOLLOW_SEGMENTATION, MediaConvert generates thumbnail playlist entries that align exactly with video segment boundaries. FOLLOW_SEGMENTATION requires 1x1 tiling.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IntervalCadence>))]
public sealed class IntervalCadence : OpenStringEnum<IntervalCadence>
{
    private IntervalCadence(string value) : base(value)
    {
    }

    public static readonly IntervalCadence FollowIframe = new("FOLLOW_IFRAME");

    public static readonly IntervalCadence FollowCustom = new("FOLLOW_CUSTOM");

    public static readonly IntervalCadence FollowSegmentation = new("FOLLOW_SEGMENTATION");

    public TResult Match<TResult>(Func<TResult> onFollowIframe,
        Func<TResult> onFollowCustom,
        Func<TResult> onFollowSegmentation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FollowIframe => onFollowIframe(),
            _ when this == FollowCustom => onFollowCustom(),
            _ when this == FollowSegmentation => onFollowSegmentation(),
            _ => otherwise(Value)
        };

    public void Match(Action onFollowIframe,
        Action onFollowCustom,
        Action onFollowSegmentation,
        Action<string> otherwise)
    {
        if (this == FollowIframe) onFollowIframe();
        else if (this == FollowCustom) onFollowCustom();
        else if (this == FollowSegmentation) onFollowSegmentation();
        else otherwise(Value);
    }
}
