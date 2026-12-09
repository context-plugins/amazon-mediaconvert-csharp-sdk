using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify whether the encoder uses B-frames as reference frames for other pictures in the same GOP. Choose Allow to allow the encoder to use B-frames as reference frames. Choose Don't allow to prevent the encoder from using B-frames as reference frames.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GopBReferenceVariantApmjxv>))]
public sealed class GopBReferenceVariantApmjxv : OpenStringEnum<GopBReferenceVariantApmjxv>
{
    private GopBReferenceVariantApmjxv(string value) : base(value)
    {
    }

    public static readonly GopBReferenceVariantApmjxv Disabled = new("DISABLED");

    public static readonly GopBReferenceVariantApmjxv Enabled = new("ENABLED");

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
