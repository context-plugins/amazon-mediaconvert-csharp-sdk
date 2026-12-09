using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Inserts segmentation markers at each segmentation_time period. rai_segstart sets the Random Access Indicator bit in the adaptation field. rai_adapt sets the RAI bit and adds the current timecode in the private data bytes. psi_segstart inserts PAT and PMT tables at the start of segments. ebp adds Encoder Boundary Point information to the adaptation field as per OpenCable specification OC-SP-EBP-I01-130118. ebp_legacy adds Encoder Boundary Point information to the adaptation field using a legacy proprietary format.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SegmentationMarkers>))]
public sealed class SegmentationMarkers : OpenStringEnum<SegmentationMarkers>
{
    private SegmentationMarkers(string value) : base(value)
    {
    }

    public static readonly SegmentationMarkers None = new("NONE");

    public static readonly SegmentationMarkers RaiSegstart = new("RAI_SEGSTART");

    public static readonly SegmentationMarkers RaiAdapt = new("RAI_ADAPT");

    public static readonly SegmentationMarkers PsiSegstart = new("PSI_SEGSTART");

    public static readonly SegmentationMarkers Ebp = new("EBP");

    public static readonly SegmentationMarkers EbpLegacy = new("EBP_LEGACY");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onRaiSegstart,
        Func<TResult> onRaiAdapt,
        Func<TResult> onPsiSegstart,
        Func<TResult> onEbp,
        Func<TResult> onEbpLegacy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == RaiSegstart => onRaiSegstart(),
            _ when this == RaiAdapt => onRaiAdapt(),
            _ when this == PsiSegstart => onPsiSegstart(),
            _ when this == Ebp => onEbp(),
            _ when this == EbpLegacy => onEbpLegacy(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone,
        Action onRaiSegstart,
        Action onRaiAdapt,
        Action onPsiSegstart,
        Action onEbp,
        Action onEbpLegacy,
        Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == RaiSegstart) onRaiSegstart();
        else if (this == RaiAdapt) onRaiAdapt();
        else if (this == PsiSegstart) onPsiSegstart();
        else if (this == Ebp) onEbp();
        else if (this == EbpLegacy) onEbpLegacy();
        else otherwise(Value);
    }
}
