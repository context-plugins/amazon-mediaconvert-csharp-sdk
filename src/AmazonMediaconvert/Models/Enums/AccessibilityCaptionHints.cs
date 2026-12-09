using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Optional. Choose Include to have MediaConvert mark up your DASH manifest with elements for embedded 608 captions. This markup isn't generally required, but some video players require it to discover and play embedded 608 captions. Keep the default value, Exclude, to leave these elements out. When you enable this setting, this is the markup that MediaConvert includes in your manifest:
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AccessibilityCaptionHints>))]
public sealed class AccessibilityCaptionHints : OpenStringEnum<AccessibilityCaptionHints>
{
    private AccessibilityCaptionHints(string value) : base(value)
    {
    }

    public static readonly AccessibilityCaptionHints Include = new("INCLUDE");

    public static readonly AccessibilityCaptionHints Exclude = new("EXCLUDE");

    public TResult Match<TResult>(Func<TResult> onInclude, Func<TResult> onExclude, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Include => onInclude(),
            _ when this == Exclude => onExclude(),
            _ => otherwise(Value)
        };

    public void Match(Action onInclude, Action onExclude, Action<string> otherwise)
    {
        if (this == Include) onInclude();
        else if (this == Exclude) onExclude();
        else otherwise(Value);
    }
}
