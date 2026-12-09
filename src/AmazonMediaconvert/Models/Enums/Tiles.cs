using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Enable use of tiles, allowing horizontal as well as vertical subdivision of the encoded pictures.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Tiles>))]
public sealed class Tiles : OpenStringEnum<Tiles>
{
    private Tiles(string value) : base(value)
    {
    }

    public static readonly Tiles Disabled = new("DISABLED");

    public static readonly Tiles Enabled = new("ENABLED");

    public TResult Match<TResult>(Func<TResult> onDisabled, Func<TResult> onEnabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disabled => onDisabled(),
            _ when this == Enabled => onEnabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisabled, Action onEnabled, Action<string> otherwise)
    {
        if (this == Disabled) onDisabled();
        else if (this == Enabled) onEnabled();
        else otherwise(Value);
    }
}
