using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the encryption mode that you used to encrypt your input files.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DecryptionMode>))]
public sealed class DecryptionMode : OpenStringEnum<DecryptionMode>
{
    private DecryptionMode(string value) : base(value)
    {
    }

    public static readonly DecryptionMode AesCtr = new("AES_CTR");

    public static readonly DecryptionMode AesCbc = new("AES_CBC");

    public static readonly DecryptionMode AesGcm = new("AES_GCM");

    public TResult Match<TResult>(Func<TResult> onAesCtr,
        Func<TResult> onAesCbc,
        Func<TResult> onAesGcm,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AesCtr => onAesCtr(),
            _ when this == AesCbc => onAesCbc(),
            _ when this == AesGcm => onAesGcm(),
            _ => otherwise(Value)
        };

    public void Match(Action onAesCtr, Action onAesCbc, Action onAesGcm, Action<string> otherwise)
    {
        if (this == AesCtr) onAesCtr();
        else if (this == AesCbc) onAesCbc();
        else if (this == AesGcm) onAesGcm();
        else otherwise(Value);
    }
}
