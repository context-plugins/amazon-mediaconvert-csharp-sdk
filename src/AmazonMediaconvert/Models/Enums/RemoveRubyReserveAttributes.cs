using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Optionally remove any tts:rubyReserve attributes present in your input, that do not have a tts:ruby attribute in the same element, from your output. Use if your vertical Japanese output captions have alignment issues. To remove ruby reserve attributes when present: Choose Enabled. To not remove any ruby reserve attributes: Keep the default value, Disabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RemoveRubyReserveAttributes>))]
public sealed class RemoveRubyReserveAttributes : OpenStringEnum<RemoveRubyReserveAttributes>
{
    private RemoveRubyReserveAttributes(string value) : base(value)
    {
    }

    public static readonly RemoveRubyReserveAttributes Disabled = new("DISABLED");

    public static readonly RemoveRubyReserveAttributes Enabled = new("ENABLED");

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
