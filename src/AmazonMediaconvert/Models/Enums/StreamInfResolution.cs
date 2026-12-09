using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Include or exclude RESOLUTION attribute for video in EXT-X-STREAM-INF tag of variant manifest.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StreamInfResolution>))]
public sealed class StreamInfResolution : OpenStringEnum<StreamInfResolution>
{
    private StreamInfResolution(string value) : base(value)
    {
    }

    public static readonly StreamInfResolution Include = new("INCLUDE");

    public static readonly StreamInfResolution Exclude = new("EXCLUDE");

    public TResult Match<TResult>(Func<TResult> onInclude, Func<TResult> onExclude, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Include => onInclude(),
            _ when this == Exclude => onExclude(),
            _ => otherwise(Value)
        };

    public void Match(Action onInclude, Action onExclude, Action<string> otherwise)
    {
        if (this == Include) onInclude();
        else if (this == Exclude) onExclude();
        else otherwise(Value);
    }
}
