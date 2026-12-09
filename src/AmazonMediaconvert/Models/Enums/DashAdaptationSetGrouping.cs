using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<DashAdaptationSetGrouping>))]
public sealed class DashAdaptationSetGrouping : OpenStringEnum<DashAdaptationSetGrouping>
{
    private DashAdaptationSetGrouping(string value) : base(value)
    {
    }

    public static readonly DashAdaptationSetGrouping Codec = new("CODEC");

    public TResult Match<TResult>(Func<TResult> onCodec, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Codec => onCodec(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodec, Action<string> otherwise)
    {
        if (this == Codec) onCodec();
        else otherwise(Value);
    }
}
