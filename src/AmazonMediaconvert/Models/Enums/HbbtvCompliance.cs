using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Supports HbbTV specification as indicated
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HbbtvCompliance>))]
public sealed class HbbtvCompliance : OpenStringEnum<HbbtvCompliance>
{
    private HbbtvCompliance(string value) : base(value)
    {
    }

    public static readonly HbbtvCompliance Hbbtv15 = new("HBBTV_1_5");

    public static readonly HbbtvCompliance None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onHbbtv15, Func<TResult> onNone, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Hbbtv15 => onHbbtv15(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onHbbtv15, Action onNone, Action<string> otherwise)
    {
        if (this == Hbbtv15) onHbbtv15();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
