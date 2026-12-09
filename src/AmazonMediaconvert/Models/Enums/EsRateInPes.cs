using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Controls whether to include the ES Rate field in the PES header.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EsRateInPes>))]
public sealed class EsRateInPes : OpenStringEnum<EsRateInPes>
{
    private EsRateInPes(string value) : base(value)
    {
    }

    public static readonly EsRateInPes Include = new("INCLUDE");

    public static readonly EsRateInPes Exclude = new("EXCLUDE");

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
