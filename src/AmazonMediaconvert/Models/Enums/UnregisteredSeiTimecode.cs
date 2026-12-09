using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Inserts timecode for each frame as 4 bytes of an unregistered SEI message.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UnregisteredSeiTimecode>))]
public sealed class UnregisteredSeiTimecode : OpenStringEnum<UnregisteredSeiTimecode>
{
    private UnregisteredSeiTimecode(string value) : base(value)
    {
    }

    public static readonly UnregisteredSeiTimecode Disabled = new("DISABLED");

    public static readonly UnregisteredSeiTimecode Enabled = new("ENABLED");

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
