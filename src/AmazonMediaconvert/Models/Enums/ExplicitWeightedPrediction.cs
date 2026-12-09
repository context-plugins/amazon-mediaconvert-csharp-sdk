using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Enable or disable explicit weighted prediction for the H.264 encoder. Weighted prediction improves compression efficiency for content with fading or brightness changes between frames.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExplicitWeightedPrediction>))]
public sealed class ExplicitWeightedPrediction : OpenStringEnum<ExplicitWeightedPrediction>
{
    private ExplicitWeightedPrediction(string value) : base(value)
    {
    }

    public static readonly ExplicitWeightedPrediction Disabled = new("DISABLED");

    public static readonly ExplicitWeightedPrediction Enabled = new("ENABLED");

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
