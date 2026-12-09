using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// If you are setting up the picture as a tile, you must set this to "disabled". In other configurations, you typically enter "enabled".
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MvTemporalPredictor>))]
public sealed class MvTemporalPredictor : OpenStringEnum<MvTemporalPredictor>
{
    private MvTemporalPredictor(string value) : base(value)
    {
    }

    public static readonly MvTemporalPredictor Enabled = new("ENABLED");

    public static readonly MvTemporalPredictor Disabled = new("DISABLED");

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
