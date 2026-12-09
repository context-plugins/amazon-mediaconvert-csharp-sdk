using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Enables Alternate Transfer Function SEI message for outputs using Hybrid Log Gamma (HLG) Electro-Optical Transfer Function (EOTF).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AlternateTransferFunctionSei>))]
public sealed class AlternateTransferFunctionSei : OpenStringEnum<AlternateTransferFunctionSei>
{
    private AlternateTransferFunctionSei(string value) : base(value)
    {
    }

    public static readonly AlternateTransferFunctionSei Disabled = new("DISABLED");

    public static readonly AlternateTransferFunctionSei Enabled = new("ENABLED");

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
