using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the encryption scheme that you want the service to use when encrypting your CMAF segments. Choose AES-CBC subsample or AES_CTR.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EncryptionMethod>))]
public sealed class EncryptionMethod : OpenStringEnum<EncryptionMethod>
{
    private EncryptionMethod(string value) : base(value)
    {
    }

    public static readonly EncryptionMethod SampleAes = new("SAMPLE_AES");

    public static readonly EncryptionMethod AesCtr = new("AES_CTR");

    public TResult Match<TResult>(Func<TResult> onSampleAes, Func<TResult> onAesCtr, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SampleAes => onSampleAes(),
            _ when this == AesCtr => onAesCtr(),
            _ => otherwise(Value)
        };

    public void Match(Action onSampleAes, Action onAesCtr, Action<string> otherwise)
    {
        if (this == SampleAes) onSampleAes();
        else if (this == AesCtr) onAesCtr();
        else otherwise(Value);
    }
}
