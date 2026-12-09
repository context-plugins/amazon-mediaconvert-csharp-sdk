using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify which source for language code takes precedence for this audio track. When you choose Follow input, the service uses the language code from the input track if it's present. If there's no languge code on the input track, the service uses the code that you specify in the setting Language code. When you choose Use configured, the service uses the language code that you specify.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LanguageCodeControl>))]
public sealed class LanguageCodeControl : OpenStringEnum<LanguageCodeControl>
{
    private LanguageCodeControl(string value) : base(value)
    {
    }

    public static readonly LanguageCodeControl FollowInput = new("FOLLOW_INPUT");

    public static readonly LanguageCodeControl UseConfigured = new("USE_CONFIGURED");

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
