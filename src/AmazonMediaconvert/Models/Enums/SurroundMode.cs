using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// When encoding 2/0 audio, sets whether Dolby Surround is matrix encoded into the two channels.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SurroundMode>))]
public sealed class SurroundMode : OpenStringEnum<SurroundMode>
{
    private SurroundMode(string value) : base(value)
    {
    }

    public static readonly SurroundMode NotIndicated = new("NOT_INDICATED");

    public static readonly SurroundMode Enabled = new("ENABLED");

    public static readonly SurroundMode Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onNotIndicated,
        Func<TResult> onEnabled,
        Func<TResult> onDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NotIndicated => onNotIndicated(),
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onNotIndicated, Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == NotIndicated) onNotIndicated();
        else if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
