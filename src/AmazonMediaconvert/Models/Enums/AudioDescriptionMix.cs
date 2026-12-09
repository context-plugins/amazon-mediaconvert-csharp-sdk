using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Choose BROADCASTER_MIXED_AD when the input contains pre-mixed main audio + audio description (AD) as a stereo pair. The value for AudioType will be set to 3, which signals to downstream systems that this stream contains "broadcaster mixed AD". Note that the input received by the encoder must contain pre-mixed audio; the encoder does not perform the mixing. When you choose BROADCASTER_MIXED_AD, the encoder ignores any values you provide in AudioType and FollowInputAudioType. Choose NONE when the input does not contain pre-mixed audio + audio description (AD). In this case, the encoder will use
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AudioDescriptionMix>))]
public sealed class AudioDescriptionMix : OpenStringEnum<AudioDescriptionMix>
{
    private AudioDescriptionMix(string value) : base(value)
    {
    }

    public static readonly AudioDescriptionMix BroadcasterMixedAd = new("BROADCASTER_MIXED_AD");

    public static readonly AudioDescriptionMix None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onBroadcasterMixedAd,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BroadcasterMixedAd => onBroadcasterMixedAd(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onBroadcasterMixedAd, Action onNone, Action<string> otherwise)
    {
        if (this == BroadcasterMixedAd) onBroadcasterMixedAd();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
