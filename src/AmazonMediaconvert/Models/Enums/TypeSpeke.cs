using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify whether your DRM encryption key is static or from a key provider that follows the SPEKE standard. For more information about SPEKE, see https://docs.aws.amazon.com/speke/latest/documentation/what-is-speke.html.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeSpeke>))]
public sealed class TypeSpeke : OpenStringEnum<TypeSpeke>
{
    private TypeSpeke(string value) : base(value)
    {
    }

    public static readonly TypeSpeke Speke = new("SPEKE");

    public static readonly TypeSpeke StaticKey = new("STATIC_KEY");

    public TResult Match<TResult>(Func<TResult> onSpeke, Func<TResult> onStaticKey, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Speke => onSpeke(),
            _ when this == StaticKey => onStaticKey(),
            _ => otherwise(Value)
        };

    public void Match(Action onSpeke, Action onStaticKey, Action<string> otherwise)
    {
        if (this == Speke) onSpeke();
        else if (this == StaticKey) onStaticKey();
        else otherwise(Value);
    }
}
