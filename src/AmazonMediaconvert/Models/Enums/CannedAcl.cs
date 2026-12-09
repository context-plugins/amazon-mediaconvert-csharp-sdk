using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Choose an Amazon S3 canned ACL for MediaConvert to apply to this output.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CannedAcl>))]
public sealed class CannedAcl : OpenStringEnum<CannedAcl>
{
    private CannedAcl(string value) : base(value)
    {
    }

    public static readonly CannedAcl PublicRead = new("PUBLIC_READ");

    public static readonly CannedAcl AuthenticatedRead = new("AUTHENTICATED_READ");

    public static readonly CannedAcl BucketOwnerRead = new("BUCKET_OWNER_READ");

    public static readonly CannedAcl BucketOwnerFullControl = new("BUCKET_OWNER_FULL_CONTROL");

    public TResult Match<TResult>(Func<TResult> onPublicRead,
        Func<TResult> onAuthenticatedRead,
        Func<TResult> onBucketOwnerRead,
        Func<TResult> onBucketOwnerFullControl,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PublicRead => onPublicRead(),
            _ when this == AuthenticatedRead => onAuthenticatedRead(),
            _ when this == BucketOwnerRead => onBucketOwnerRead(),
            _ when this == BucketOwnerFullControl => onBucketOwnerFullControl(),
            _ => otherwise(Value)
        };

    public void Match(Action onPublicRead,
        Action onAuthenticatedRead,
        Action onBucketOwnerRead,
        Action onBucketOwnerFullControl,
        Action<string> otherwise)
    {
        if (this == PublicRead) onPublicRead();
        else if (this == AuthenticatedRead) onAuthenticatedRead();
        else if (this == BucketOwnerRead) onBucketOwnerRead();
        else if (this == BucketOwnerFullControl) onBucketOwnerFullControl();
        else otherwise(Value);
    }
}
