using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify whether your input audio has an additional center rear surround channel matrix encoded into your left and right surround channels.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SurroundExMode>))]
public sealed class SurroundExMode : OpenStringEnum<SurroundExMode>
{
    private SurroundExMode(string value) : base(value)
    {
    }

    public static readonly SurroundExMode NotIndicated = new("NOT_INDICATED");

    public static readonly SurroundExMode Enabled = new("ENABLED");

    public static readonly SurroundExMode Disabled = new("DISABLED");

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
