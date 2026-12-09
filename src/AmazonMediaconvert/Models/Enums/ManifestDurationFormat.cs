using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Indicates whether the output manifest should use floating point values for segment duration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ManifestDurationFormat>))]
public sealed class ManifestDurationFormat : OpenStringEnum<ManifestDurationFormat>
{
    private ManifestDurationFormat(string value) : base(value)
    {
    }

    public static readonly ManifestDurationFormat FloatingPoint = new("FLOATING_POINT");

    public static readonly ManifestDurationFormat Integer = new("INTEGER");

    public TResult Match<TResult>(Func<TResult> onFloatingPoint,
        Func<TResult> onInteger,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FloatingPoint => onFloatingPoint(),
            _ when this == Integer => onInteger(),
            _ => otherwise(Value)
        };

    public void Match(Action onFloatingPoint, Action onInteger, Action<string> otherwise)
    {
        if (this == FloatingPoint) onFloatingPoint();
        else if (this == Integer) onInteger();
        else otherwise(Value);
    }
}
