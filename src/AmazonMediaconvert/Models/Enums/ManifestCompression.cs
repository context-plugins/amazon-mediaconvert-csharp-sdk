using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// When set to GZIP, compresses HLS playlist.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ManifestCompression>))]
public sealed class ManifestCompression : OpenStringEnum<ManifestCompression>
{
    private ManifestCompression(string value) : base(value)
    {
    }

    public static readonly ManifestCompression Gzip = new("GZIP");

    public static readonly ManifestCompression None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onGzip, Func<TResult> onNone, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Gzip => onGzip(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onGzip, Action onNone, Action<string> otherwise)
    {
        if (this == Gzip) onGzip();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
