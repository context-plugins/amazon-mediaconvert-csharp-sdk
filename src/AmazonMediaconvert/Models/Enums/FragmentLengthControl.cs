using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify how you want MediaConvert to determine the fragment length. Choose Exact to have the encoder use the exact length that you specify with the setting Fragment length. This might result in extra I-frames. Choose Multiple of GOP to have the encoder round up the segment lengths to match the next GOP boundary.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FragmentLengthControl>))]
public sealed class FragmentLengthControl : OpenStringEnum<FragmentLengthControl>
{
    private FragmentLengthControl(string value) : base(value)
    {
    }

    public static readonly FragmentLengthControl Exact = new("EXACT");

    public static readonly FragmentLengthControl GopMultiple = new("GOP_MULTIPLE");

    public TResult Match<TResult>(Func<TResult> onExact,
        Func<TResult> onGopMultiple,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Exact => onExact(),
            _ when this == GopMultiple => onGopMultiple(),
            _ => otherwise(Value)
        };

    public void Match(Action onExact, Action onGopMultiple, Action<string> otherwise)
    {
        if (this == Exact) onExact();
        else if (this == GopMultiple) onGopMultiple();
        else otherwise(Value);
    }
}
