using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// This field applies only if the Streams &gt; Advanced &gt; Framerate field is set to 29.970. This field works with the Streams &gt; Advanced &gt; Preprocessors &gt; Deinterlacer field and the Streams &gt; Advanced &gt; Interlaced Mode field to identify the scan type for the output: Progressive, Interlaced, Hard Telecine or Soft Telecine. - Hard: produces 29.97i output from 23.976 input. - Soft: produces 23.976; the player converts this output to 29.97i.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TelecineH265Settings>))]
public sealed class TelecineH265Settings : OpenStringEnum<TelecineH265Settings>
{
    private TelecineH265Settings(string value) : base(value)
    {
    }

    public static readonly TelecineH265Settings None = new("NONE");

    public static readonly TelecineH265Settings Soft = new("SOFT");

    public static readonly TelecineH265Settings Hard = new("HARD");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onSoft,
        Func<TResult> onHard,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Soft => onSoft(),
            _ when this == Hard => onHard(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onSoft, Action onHard, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Soft) onSoft();
        else if (this == Hard) onHard();
        else otherwise(Value);
    }
}
