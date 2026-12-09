using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify whether this set of input captions appears in your outputs in both 608 and 708 format. If you choose Upconvert, MediaConvert includes the captions data in two ways: it passes the 608 data through using the 608 compatibility bytes fields of the 708 wrapper, and it also translates the 608 data into 708.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Convert608To708>))]
public sealed class Convert608To708 : OpenStringEnum<Convert608To708>
{
    private Convert608To708(string value) : base(value)
    {
    }

    public static readonly Convert608To708 Upconvert = new("UPCONVERT");

    public static readonly Convert608To708 Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onUpconvert,
        Func<TResult> onDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Upconvert => onUpconvert(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onUpconvert, Action onDisabled, Action<string> otherwise)
    {
        if (this == Upconvert) onUpconvert();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
