using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the file format for your wave audio output. To use a RIFF wave format: Keep the default value, RIFF. If your output audio is likely to exceed 4GB in file size, or if you otherwise need the extended support of the RF64 format: Choose RF64. If your player only supports the extensible wave format: Choose Extensible.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Format>))]
public sealed class Format : OpenStringEnum<Format>
{
    private Format(string value) : base(value)
    {
    }

    public static readonly Format Riff = new("RIFF");

    public static readonly Format Rf64 = new("RF64");

    public static readonly Format Extensible = new("EXTENSIBLE");

    public TResult Match<TResult>(Func<TResult> onRiff,
        Func<TResult> onRf64,
        Func<TResult> onExtensible,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Riff => onRiff(),
            _ when this == Rf64 => onRf64(),
            _ when this == Extensible => onExtensible(),
            _ => otherwise(Value)
        };

    public void Match(Action onRiff, Action onRf64, Action onExtensible, Action<string> otherwise)
    {
        if (this == Riff) onRiff();
        else if (this == Rf64) onRf64();
        else if (this == Extensible) onExtensible();
        else otherwise(Value);
    }
}
