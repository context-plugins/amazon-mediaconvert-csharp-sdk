using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Use Profile to specify the type of Apple ProRes codec to use for this output.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodecProfileProresSettings>))]
public sealed class CodecProfileProresSettings : OpenStringEnum<CodecProfileProresSettings>
{
    private CodecProfileProresSettings(string value) : base(value)
    {
    }

    public static readonly CodecProfileProresSettings AppleProres422 = new("APPLE_PRORES_422");

    public static readonly CodecProfileProresSettings AppleProres422Hq = new("APPLE_PRORES_422_HQ");

    public static readonly CodecProfileProresSettings AppleProres422Lt = new("APPLE_PRORES_422_LT");

    public static readonly CodecProfileProresSettings AppleProres422Proxy = new("APPLE_PRORES_422_PROXY");

    public static readonly CodecProfileProresSettings AppleProres4444 = new("APPLE_PRORES_4444");

    public static readonly CodecProfileProresSettings AppleProres4444Xq = new("APPLE_PRORES_4444_XQ");

    public TResult Match<TResult>(Func<TResult> onAppleProres422,
        Func<TResult> onAppleProres422Hq,
        Func<TResult> onAppleProres422Lt,
        Func<TResult> onAppleProres422Proxy,
        Func<TResult> onAppleProres4444,
        Func<TResult> onAppleProres4444Xq,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AppleProres422 => onAppleProres422(),
            _ when this == AppleProres422Hq => onAppleProres422Hq(),
            _ when this == AppleProres422Lt => onAppleProres422Lt(),
            _ when this == AppleProres422Proxy => onAppleProres422Proxy(),
            _ when this == AppleProres4444 => onAppleProres4444(),
            _ when this == AppleProres4444Xq => onAppleProres4444Xq(),
            _ => otherwise(Value)
        };

    public void Match(Action onAppleProres422,
        Action onAppleProres422Hq,
        Action onAppleProres422Lt,
        Action onAppleProres422Proxy,
        Action onAppleProres4444,
        Action onAppleProres4444Xq,
        Action<string> otherwise)
    {
        if (this == AppleProres422) onAppleProres422();
        else if (this == AppleProres422Hq) onAppleProres422Hq();
        else if (this == AppleProres422Lt) onAppleProres422Lt();
        else if (this == AppleProres422Proxy) onAppleProres422Proxy();
        else if (this == AppleProres4444) onAppleProres4444();
        else if (this == AppleProres4444Xq) onAppleProres4444Xq();
        else otherwise(Value);
    }
}
