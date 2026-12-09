using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Choose BROADCASTER_MIXED_AD when the input contains pre-mixed main audio + audio description (AD) as a stereo pair. The value for AudioType will be set to 3, which signals to downstream systems that this stream contains "broadcaster mixed AD". Note that the input received by the encoder must contain pre-mixed audio; the encoder does not perform the mixing. When you choose BROADCASTER_MIXED_AD, the encoder ignores any values you provide in AudioType and FollowInputAudioType. Choose NORMAL when the input does not contain pre-mixed audio + audio description (AD). In this case, the encoder will us
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AudioDescriptionBroadcasterMix>))]
public sealed class AudioDescriptionBroadcasterMix : OpenStringEnum<AudioDescriptionBroadcasterMix>
{
    private AudioDescriptionBroadcasterMix(string value) : base(value)
    {
    }

    public static readonly AudioDescriptionBroadcasterMix BroadcasterMixedAd = new("BROADCASTER_MIXED_AD");

    public static readonly AudioDescriptionBroadcasterMix Normal = new("NORMAL");

    public TResult Match<TResult>(Func<TResult> onBroadcasterMixedAd,
        Func<TResult> onNormal,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BroadcasterMixedAd => onBroadcasterMixedAd(),
            _ when this == Normal => onNormal(),
            _ => otherwise(Value)
        };

    public void Match(Action onBroadcasterMixedAd, Action onNormal, Action<string> otherwise)
    {
        if (this == BroadcasterMixedAd) onBroadcasterMixedAd();
        else if (this == Normal) onNormal();
        else otherwise(Value);
    }
}
