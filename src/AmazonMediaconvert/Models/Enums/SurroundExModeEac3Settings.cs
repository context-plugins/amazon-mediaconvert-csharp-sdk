using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// When encoding 3/2 audio, sets whether an extra center back surround channel is matrix encoded into the left and right surround channels.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SurroundExModeEac3Settings>))]
public sealed class SurroundExModeEac3Settings : OpenStringEnum<SurroundExModeEac3Settings>
{
    private SurroundExModeEac3Settings(string value) : base(value)
    {
    }

    public static readonly SurroundExModeEac3Settings NotIndicated = new("NOT_INDICATED");

    public static readonly SurroundExModeEac3Settings Enabled = new("ENABLED");

    public static readonly SurroundExModeEac3Settings Disabled = new("DISABLED");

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
