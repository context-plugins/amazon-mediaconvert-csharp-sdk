using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the S3 storage class to use for this output. To use your destination's default storage class: Keep the default value, Not set. For more information about S3 storage classes, see https://docs.aws.amazon.com/AmazonS3/latest/userguide/storage-class-intro.html
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StorageClass>))]
public sealed class StorageClass : OpenStringEnum<StorageClass>
{
    private StorageClass(string value) : base(value)
    {
    }

    public static readonly StorageClass Standard = new("STANDARD");

    public static readonly StorageClass ReducedRedundancy = new("REDUCED_REDUNDANCY");

    public static readonly StorageClass StandardIa = new("STANDARD_IA");

    public static readonly StorageClass OnezoneIa = new("ONEZONE_IA");

    public static readonly StorageClass IntelligentTiering = new("INTELLIGENT_TIERING");

    public static readonly StorageClass Glacier = new("GLACIER");

    public static readonly StorageClass DeepArchive = new("DEEP_ARCHIVE");

    public static readonly StorageClass GlacierIr = new("GLACIER_IR");

    public TResult Match<TResult>(Func<TResult> onStandard,
        Func<TResult> onReducedRedundancy,
        Func<TResult> onStandardIa,
        Func<TResult> onOnezoneIa,
        Func<TResult> onIntelligentTiering,
        Func<TResult> onGlacier,
        Func<TResult> onDeepArchive,
        Func<TResult> onGlacierIr,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == ReducedRedundancy => onReducedRedundancy(),
            _ when this == StandardIa => onStandardIa(),
            _ when this == OnezoneIa => onOnezoneIa(),
            _ when this == IntelligentTiering => onIntelligentTiering(),
            _ when this == Glacier => onGlacier(),
            _ when this == DeepArchive => onDeepArchive(),
            _ when this == GlacierIr => onGlacierIr(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard,
        Action onReducedRedundancy,
        Action onStandardIa,
        Action onOnezoneIa,
        Action onIntelligentTiering,
        Action onGlacier,
        Action onDeepArchive,
        Action onGlacierIr,
        Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == ReducedRedundancy) onReducedRedundancy();
        else if (this == StandardIa) onStandardIa();
        else if (this == OnezoneIa) onOnezoneIa();
        else if (this == IntelligentTiering) onIntelligentTiering();
        else if (this == Glacier) onGlacier();
        else if (this == DeepArchive) onDeepArchive();
        else if (this == GlacierIr) onGlacierIr();
        else otherwise(Value);
    }
}
