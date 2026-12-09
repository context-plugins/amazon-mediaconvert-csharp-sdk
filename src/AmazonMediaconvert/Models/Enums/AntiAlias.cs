using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// The anti-alias filter is automatically applied to all outputs. The service no longer accepts the value DISABLED for AntiAlias. If you specify that in your job, the service will ignore the setting.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AntiAlias>))]
public sealed class AntiAlias : OpenStringEnum<AntiAlias>
{
    private AntiAlias(string value) : base(value)
    {
    }

    public static readonly AntiAlias Disabled = new("DISABLED");

    public static readonly AntiAlias Enabled = new("ENABLED");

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
