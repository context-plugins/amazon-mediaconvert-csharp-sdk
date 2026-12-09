using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Activates a DC highpass filter for all input channels.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DcFilter>))]
public sealed class DcFilter : OpenStringEnum<DcFilter>
{
    private DcFilter(string value) : base(value)
    {
    }

    public static readonly DcFilter Enabled = new("ENABLED");

    public static readonly DcFilter Disabled = new("DISABLED");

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
