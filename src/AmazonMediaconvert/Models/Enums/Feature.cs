using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Feature>))]
public sealed class Feature : OpenStringEnum<Feature>
{
    private Feature(string value) : base(value)
    {
    }

    public static readonly Feature SmartCrop = new("SMART_CROP");

    public static readonly Feature SmartSubtitle = new("SMART_SUBTITLE");

    public TResult Match<TResult>(Func<TResult> onSmartCrop,
        Func<TResult> onSmartSubtitle,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SmartCrop => onSmartCrop(),
            _ when this == SmartSubtitle => onSmartSubtitle(),
            _ => otherwise(Value)
        };

    public void Match(Action onSmartCrop, Action onSmartSubtitle, Action<string> otherwise)
    {
        if (this == SmartCrop) onSmartCrop();
        else if (this == SmartSubtitle) onSmartSubtitle();
        else otherwise(Value);
    }
}
