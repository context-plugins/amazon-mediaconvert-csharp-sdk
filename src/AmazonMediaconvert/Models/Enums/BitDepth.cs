using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the Bit depth. You can choose 8-bit or 10-bit.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BitDepth>))]
public sealed class BitDepth : OpenStringEnum<BitDepth>
{
    private BitDepth(string value) : base(value)
    {
    }

    public static readonly BitDepth Bit8 = new("BIT_8");

    public static readonly BitDepth Bit10 = new("BIT_10");

    public TResult Match<TResult>(Func<TResult> onBit8, Func<TResult> onBit10, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Bit8 => onBit8(),
            _ when this == Bit10 => onBit10(),
            _ => otherwise(Value)
        };

    public void Match(Action onBit8, Action onBit10, Action<string> otherwise)
    {
        if (this == Bit8) onBit8();
        else if (this == Bit10) onBit10();
        else otherwise(Value);
    }
}
