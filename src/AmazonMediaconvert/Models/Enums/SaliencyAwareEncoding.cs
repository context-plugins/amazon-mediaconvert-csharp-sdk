using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify whether to apply Saliency aware encoding to your output. Use to improve the perceptual video quality of your output by allocating more encoding bits to the prominent or noticeable parts of your content. To apply saliency aware encoding, when possible: We recommend that you choose Preferred. The effects of Saliency aware encoding are best seen in lower bitrate outputs. When you choose Preferred, note that Saliency aware encoding will only apply to outputs that are 720p or higher in resolution. To not apply saliency aware encoding, prioritizing encoding speed over perceptual video qualit
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SaliencyAwareEncoding>))]
public sealed class SaliencyAwareEncoding : OpenStringEnum<SaliencyAwareEncoding>
{
    private SaliencyAwareEncoding(string value) : base(value)
    {
    }

    public static readonly SaliencyAwareEncoding Disabled = new("DISABLED");

    public static readonly SaliencyAwareEncoding Preferred = new("PREFERRED");

    public TResult Match<TResult>(Func<TResult> onDisabled,
        Func<TResult> onPreferred,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disabled => onDisabled(),
            _ when this == Preferred => onPreferred(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisabled, Action onPreferred, Action<string> otherwise)
    {
        if (this == Disabled) onDisabled();
        else if (this == Preferred) onPreferred();
        else otherwise(Value);
    }
}
