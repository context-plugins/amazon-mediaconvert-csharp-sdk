using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// When set to FOLLOW_INPUT, if the input contains an ISO 639 audio_type, then that value is passed through to the output. If the input contains no ISO 639 audio_type, the value in Audio Type is included in the output. Otherwise the value in Audio Type is included in the output. Note that this field and audioType are both ignored if audioDescriptionBroadcasterMix is set to BROADCASTER_MIXED_AD.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AudioTypeControl>))]
public sealed class AudioTypeControl : OpenStringEnum<AudioTypeControl>
{
    private AudioTypeControl(string value) : base(value)
    {
    }

    public static readonly AudioTypeControl FollowInput = new("FOLLOW_INPUT");

    public static readonly AudioTypeControl UseConfigured = new("USE_CONFIGURED");

    public TResult Match<TResult>(Func<TResult> onFollowInput,
        Func<TResult> onUseConfigured,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FollowInput => onFollowInput(),
            _ when this == UseConfigured => onUseConfigured(),
            _ => otherwise(Value)
        };

    public void Match(Action onFollowInput, Action onUseConfigured, Action<string> otherwise)
    {
        if (this == FollowInput) onFollowInput();
        else if (this == UseConfigured) onUseConfigured();
        else otherwise(Value);
    }
}
