using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specification to use (RFC-6381 or the default RFC-4281) during m3u8 playlist generation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodecSpecification>))]
public sealed class CodecSpecification : OpenStringEnum<CodecSpecification>
{
    private CodecSpecification(string value) : base(value)
    {
    }

    public static readonly CodecSpecification Rfc6381 = new("RFC_6381");

    public static readonly CodecSpecification Rfc4281 = new("RFC_4281");

    public TResult Match<TResult>(Func<TResult> onRfc6381, Func<TResult> onRfc4281, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Rfc6381 => onRfc6381(),
            _ when this == Rfc4281 => onRfc4281(),
            _ => otherwise(Value)
        };

    public void Match(Action onRfc6381, Action onRfc4281, Action<string> otherwise)
    {
        if (this == Rfc6381) onRfc6381();
        else if (this == Rfc4281) onRfc4281();
        else otherwise(Value);
    }
}
