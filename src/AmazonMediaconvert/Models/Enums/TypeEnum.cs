using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Use Min top rendition size to specify a minimum size for the highest resolution in your ABR stack. * The highest resolution in your ABR stack will be equal to or greater than the value that you enter. For example: If you specify 1280x720 the highest resolution in your ABR stack will be equal to or greater than 1280x720. * If you specify a value for Max resolution, the value that you specify for Min top rendition size must be less than, or equal to, Max resolution. Use Min bottom rendition size to specify a minimum size for the lowest resolution in your ABR stack. * The lowest resolution in you
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum MinTopRenditionSize = new("MIN_TOP_RENDITION_SIZE");

    public static readonly TypeEnum MinBottomRenditionSize = new("MIN_BOTTOM_RENDITION_SIZE");

    public static readonly TypeEnum ForceIncludeRenditions = new("FORCE_INCLUDE_RENDITIONS");

    public static readonly TypeEnum AllowedRenditions = new("ALLOWED_RENDITIONS");

    public TResult Match<TResult>(Func<TResult> onMinTopRenditionSize,
        Func<TResult> onMinBottomRenditionSize,
        Func<TResult> onForceIncludeRenditions,
        Func<TResult> onAllowedRenditions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MinTopRenditionSize => onMinTopRenditionSize(),
            _ when this == MinBottomRenditionSize => onMinBottomRenditionSize(),
            _ when this == ForceIncludeRenditions => onForceIncludeRenditions(),
            _ when this == AllowedRenditions => onAllowedRenditions(),
            _ => otherwise(Value)
        };

    public void Match(Action onMinTopRenditionSize,
        Action onMinBottomRenditionSize,
        Action onForceIncludeRenditions,
        Action onAllowedRenditions,
        Action<string> otherwise)
    {
        if (this == MinTopRenditionSize) onMinTopRenditionSize();
        else if (this == MinBottomRenditionSize) onMinBottomRenditionSize();
        else if (this == ForceIncludeRenditions) onForceIncludeRenditions();
        else if (this == AllowedRenditions) onAllowedRenditions();
        else otherwise(Value);
    }
}
