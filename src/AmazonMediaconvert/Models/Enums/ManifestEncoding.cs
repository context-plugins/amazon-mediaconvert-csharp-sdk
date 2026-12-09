using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Use Manifest encoding to specify the encoding format for the server and client manifest. Valid options are utf8 and utf16.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ManifestEncoding>))]
public sealed class ManifestEncoding : OpenStringEnum<ManifestEncoding>
{
    private ManifestEncoding(string value) : base(value)
    {
    }

    public static readonly ManifestEncoding Utf8 = new("UTF8");

    public static readonly ManifestEncoding Utf16 = new("UTF16");

    public TResult Match<TResult>(Func<TResult> onUtf8, Func<TResult> onUtf16, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Utf8 => onUtf8(),
            _ when this == Utf16 => onUtf16(),
            _ => otherwise(Value)
        };

    public void Match(Action onUtf8, Action onUtf16, Action<string> otherwise)
    {
        if (this == Utf8) onUtf8();
        else if (this == Utf16) onUtf16();
        else otherwise(Value);
    }
}
