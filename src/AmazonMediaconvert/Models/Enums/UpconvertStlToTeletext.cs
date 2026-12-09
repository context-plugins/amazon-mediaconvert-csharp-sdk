using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify whether this set of input captions appears in your outputs in both STL and Teletext format. If you choose Upconvert, MediaConvert includes the captions data in two ways: it passes the STL data through using the Teletext compatibility bytes fields of the Teletext wrapper, and it also translates the STL data into Teletext.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UpconvertStlToTeletext>))]
public sealed class UpconvertStlToTeletext : OpenStringEnum<UpconvertStlToTeletext>
{
    private UpconvertStlToTeletext(string value) : base(value)
    {
    }

    public static readonly UpconvertStlToTeletext Upconvert = new("UPCONVERT");

    public static readonly UpconvertStlToTeletext Disabled = new("DISABLED");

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
