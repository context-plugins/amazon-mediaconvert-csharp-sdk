using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Enable Dolby Dialogue Intelligence to adjust loudness based on dialogue analysis.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DialogueIntelligence>))]
public sealed class DialogueIntelligence : OpenStringEnum<DialogueIntelligence>
{
    private DialogueIntelligence(string value) : base(value)
    {
    }

    public static readonly DialogueIntelligence Enabled = new("ENABLED");

    public static readonly DialogueIntelligence Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
