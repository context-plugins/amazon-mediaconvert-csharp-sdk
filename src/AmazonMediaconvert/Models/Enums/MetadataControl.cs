using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// When set to FOLLOW_INPUT, encoder metadata will be sourced from the DD, DD+, or DolbyE decoder that supplied this audio data. If audio was not supplied from one of these streams, then the static metadata settings will be used.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MetadataControl>))]
public sealed class MetadataControl : OpenStringEnum<MetadataControl>
{
    private MetadataControl(string value) : base(value)
    {
    }

    public static readonly MetadataControl FollowInput = new("FOLLOW_INPUT");

    public static readonly MetadataControl UseConfigured = new("USE_CONFIGURED");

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
