using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Optional. Specify how the service determines the pixel aspect ratio for this output. The default behavior is to use the same pixel aspect ratio as your input video.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ParControlVp9Settings>))]
public sealed class ParControlVp9Settings : OpenStringEnum<ParControlVp9Settings>
{
    private ParControlVp9Settings(string value) : base(value)
    {
    }

    public static readonly ParControlVp9Settings InitializeFromSource = new("INITIALIZE_FROM_SOURCE");

    public static readonly ParControlVp9Settings Specified = new("SPECIFIED");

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
