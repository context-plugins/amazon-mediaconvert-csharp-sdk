using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Enable this setting to insert the EXT-X-SESSION-KEY element into the master playlist. This allows for offline Apple HLS FairPlay content protection.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OfflineEncrypted>))]
public sealed class OfflineEncrypted : OpenStringEnum<OfflineEncrypted>
{
    private OfflineEncrypted(string value) : base(value)
    {
    }

    public static readonly OfflineEncrypted Enabled = new("ENABLED");

    public static readonly OfflineEncrypted Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
