using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify whether MediaConvert generates images for trick play. Keep the default value, None, to not generate any images. Choose Thumbnail to generate tiled thumbnails. Choose Thumbnail and full frame to generate tiled thumbnails and full-resolution images of single frames. Choose Advanced to customize thumbnail and tile settings for a single trick play variant. Choose Variants to specify multiple trick play variants, each with its own thumbnail and tile settings. MediaConvert creates a child manifest for each set of images that you generate and adds corresponding entries to the parent manifest.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ImageBasedTrickPlayHlsGroupSettings>))]
public sealed class ImageBasedTrickPlayHlsGroupSettings : OpenStringEnum<ImageBasedTrickPlayHlsGroupSettings>
{
    private ImageBasedTrickPlayHlsGroupSettings(string value) : base(value)
    {
    }

    public static readonly ImageBasedTrickPlayHlsGroupSettings None = new("NONE");

    public static readonly ImageBasedTrickPlayHlsGroupSettings Thumbnail = new("THUMBNAIL");

    public static readonly ImageBasedTrickPlayHlsGroupSettings ThumbnailAndFullframe = new("THUMBNAIL_AND_FULLFRAME");

    public static readonly ImageBasedTrickPlayHlsGroupSettings Advanced = new("ADVANCED");

    public static readonly ImageBasedTrickPlayHlsGroupSettings Variants = new("VARIANTS");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onThumbnail,
        Func<TResult> onThumbnailAndFullframe,
        Func<TResult> onAdvanced,
        Func<TResult> onVariants,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Thumbnail => onThumbnail(),
            _ when this == ThumbnailAndFullframe => onThumbnailAndFullframe(),
            _ when this == Advanced => onAdvanced(),
            _ when this == Variants => onVariants(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone,
        Action onThumbnail,
        Action onThumbnailAndFullframe,
        Action onAdvanced,
        Action onVariants,
        Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Thumbnail) onThumbnail();
        else if (this == ThumbnailAndFullframe) onThumbnailAndFullframe();
        else if (this == Advanced) onAdvanced();
        else if (this == Variants) onVariants();
        else otherwise(Value);
    }
}
