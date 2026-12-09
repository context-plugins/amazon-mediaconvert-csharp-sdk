using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify how you want MediaConvert to determine segment lengths in this output group. To use the exact value that you specify under Segment length: Choose Exact. Note that this might result in additional I-frames in the output GOP. To create segment lengths that are a multiple of the GOP: Choose Multiple of GOP. MediaConvert will round up the segment lengths to match the next GOP boundary. To have MediaConvert automatically determine a segment duration that is a multiple of both the audio packets and the frame rates: Choose Match. When you do, also specify a target segment duration under Segmen
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SegmentLengthControl>))]
public sealed class SegmentLengthControl : OpenStringEnum<SegmentLengthControl>
{
    private SegmentLengthControl(string value) : base(value)
    {
    }

    public static readonly SegmentLengthControl Exact = new("EXACT");

    public static readonly SegmentLengthControl GopMultiple = new("GOP_MULTIPLE");

    public static readonly SegmentLengthControl MatchMember = new("MATCH");

    public TResult Match<TResult>(Func<TResult> onExact,
        Func<TResult> onGopMultiple,
        Func<TResult> onMatchMember,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Exact => onExact(),
            _ when this == GopMultiple => onGopMultiple(),
            _ when this == MatchMember => onMatchMember(),
            _ => otherwise(Value)
        };

    public void Match(Action onExact, Action onGopMultiple, Action onMatchMember, Action<string> otherwise)
    {
        if (this == Exact) onExact();
        else if (this == GopMultiple) onGopMultiple();
        else if (this == MatchMember) onMatchMember();
        else otherwise(Value);
    }
}
