using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Inserts a free-space box immediately after the moov box.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FreeSpaceBox>))]
public sealed class FreeSpaceBox : OpenStringEnum<FreeSpaceBox>
{
    private FreeSpaceBox(string value) : base(value)
    {
    }

    public static readonly FreeSpaceBox Include = new("INCLUDE");

    public static readonly FreeSpaceBox Exclude = new("EXCLUDE");

    public TResult Match<TResult>(Func<TResult> onInclude, Func<TResult> onExclude, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Include => onInclude(),
            _ when this == Exclude => onExclude(),
            _ => otherwise(Value)
        };

    public void Match(Action onInclude, Action onExclude, Action<string> otherwise)
    {
        if (this == Include) onInclude();
        else if (this == Exclude) onExclude();
        else otherwise(Value);
    }
}
