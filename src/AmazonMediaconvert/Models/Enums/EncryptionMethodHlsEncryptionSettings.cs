using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Encrypts the segments with the given encryption scheme. Leave blank to disable. Selecting 'Disabled' in the web interface also disables encryption.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EncryptionMethodHlsEncryptionSettings>))]
public sealed class EncryptionMethodHlsEncryptionSettings : OpenStringEnum<EncryptionMethodHlsEncryptionSettings>
{
    private EncryptionMethodHlsEncryptionSettings(string value) : base(value)
    {
    }

    public static readonly EncryptionMethodHlsEncryptionSettings Aes128 = new("AES128");

    public static readonly EncryptionMethodHlsEncryptionSettings SampleAes = new("SAMPLE_AES");

    public TResult Match<TResult>(Func<TResult> onAes128, Func<TResult> onSampleAes, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Aes128 => onAes128(),
            _ when this == SampleAes => onSampleAes(),
            _ => otherwise(Value)
        };

    public void Match(Action onAes128, Action onSampleAes, Action<string> otherwise)
    {
        if (this == Aes128) onAes128();
        else if (this == SampleAes) onSampleAes();
        else otherwise(Value);
    }
}
