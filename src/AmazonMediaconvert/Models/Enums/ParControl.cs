using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Optional. Specify how the service determines the pixel aspect ratio (PAR) for this output. The default behavior, Follow source, uses the PAR from your input video for your output. To specify a different PAR in the console, choose any value other than Follow source. When you choose SPECIFIED for this setting, you must also specify values for the parNumerator and parDenominator settings.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ParControl>))]
public sealed class ParControl : OpenStringEnum<ParControl>
{
    private ParControl(string value) : base(value)
    {
    }

    public static readonly ParControl InitializeFromSource = new("INITIALIZE_FROM_SOURCE");

    public static readonly ParControl Specified = new("SPECIFIED");

    public TResult Match<TResult>(Func<TResult> onInitializeFromSource,
        Func<TResult> onSpecified,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InitializeFromSource => onInitializeFromSource(),
            _ when this == Specified => onSpecified(),
            _ => otherwise(Value)
        };

    public void Match(Action onInitializeFromSource, Action onSpecified, Action<string> otherwise)
    {
        if (this == InitializeFromSource) onInitializeFromSource();
        else if (this == Specified) onSpecified();
        else otherwise(Value);
    }
}
