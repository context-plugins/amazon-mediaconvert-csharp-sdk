using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// The segmentation style parameter controls how segmentation markers are inserted into the transport stream. With avails, it is possible that segments may be truncated, which can influence where future segmentation markers are inserted. When a segmentation style of "reset_cadence" is selected and a segment is truncated due to an avail, we will reset the segmentation cadence. This means the subsequent segment will have a duration of of $segmentation_time seconds. When a segmentation style of "maintain_cadence" is selected and a segment is truncated due to an avail, we will not reset the segmentat
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SegmentationStyle>))]
public sealed class SegmentationStyle : OpenStringEnum<SegmentationStyle>
{
    private SegmentationStyle(string value) : base(value)
    {
    }

    public static readonly SegmentationStyle MaintainCadence = new("MAINTAIN_CADENCE");

    public static readonly SegmentationStyle ResetCadence = new("RESET_CADENCE");

    public TResult Match<TResult>(Func<TResult> onMaintainCadence,
        Func<TResult> onResetCadence,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MaintainCadence => onMaintainCadence(),
            _ when this == ResetCadence => onResetCadence(),
            _ => otherwise(Value)
        };

    public void Match(Action onMaintainCadence, Action onResetCadence, Action<string> otherwise)
    {
        if (this == MaintainCadence) onMaintainCadence();
        else if (this == ResetCadence) onResetCadence();
        else otherwise(Value);
    }
}
