using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Indicates that HDR10+ (SMPTE ST 2094-40) dynamic metadata was detected in the HEVC bitstream. Present only when detected.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Hdr10PlusPresence>))]
public sealed class Hdr10PlusPresence : OpenStringEnum<Hdr10PlusPresence>
{
    private Hdr10PlusPresence(string value) : base(value)
    {
    }

    public static readonly Hdr10PlusPresence Present = new("PRESENT");

    public TResult Match<TResult>(Func<TResult> onPresent, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Present => onPresent(),
            _ => otherwise(Value)
        };

    public void Match(Action onPresent, Action<string> otherwise)
    {
        if (this == Present) onPresent();
        else otherwise(Value);
    }
}
