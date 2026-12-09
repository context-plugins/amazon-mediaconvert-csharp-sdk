using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify how you want your data keys managed. AWS uses data keys to encrypt your content. AWS also encrypts the data keys themselves, using a customer master key (CMK), and then stores the encrypted data keys alongside your encrypted content. Use this setting to specify which AWS service manages the CMK. For simplest set up, choose Amazon S3. If you want your master key to be managed by AWS Key Management Service (KMS), choose AWS KMS. By default, when you choose AWS KMS, KMS uses the AWS managed customer master key (CMK) associated with Amazon S3 to encrypt your data keys. You can optionally c
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EncryptionType>))]
public sealed class EncryptionType : OpenStringEnum<EncryptionType>
{
    private EncryptionType(string value) : base(value)
    {
    }

    public static readonly EncryptionType ServerSideEncryptionS3 = new("SERVER_SIDE_ENCRYPTION_S3");

    public static readonly EncryptionType ServerSideEncryptionKms = new("SERVER_SIDE_ENCRYPTION_KMS");

    public TResult Match<TResult>(Func<TResult> onServerSideEncryptionS3,
        Func<TResult> onServerSideEncryptionKms,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ServerSideEncryptionS3 => onServerSideEncryptionS3(),
            _ when this == ServerSideEncryptionKms => onServerSideEncryptionKms(),
            _ => otherwise(Value)
        };

    public void Match(Action onServerSideEncryptionS3, Action onServerSideEncryptionKms, Action<string> otherwise)
    {
        if (this == ServerSideEncryptionS3) onServerSideEncryptionS3();
        else if (this == ServerSideEncryptionKms) onServerSideEncryptionKms();
        else otherwise(Value);
    }
}
