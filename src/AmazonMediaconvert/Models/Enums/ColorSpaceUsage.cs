using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// There are two sources for color metadata, the input file and the job input settings Color space and HDR master display information settings. The Color space usage setting determines which takes precedence. Choose Force to use color metadata from the input job settings. If you don't specify values for those settings, the service defaults to using metadata from your input. FALLBACK - Choose Fallback to use color metadata from the source when it is present. If there's no color metadata in your input file, the service defaults to using values you specify in the input settings.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ColorSpaceUsage>))]
public sealed class ColorSpaceUsage : OpenStringEnum<ColorSpaceUsage>
{
    private ColorSpaceUsage(string value) : base(value)
    {
    }

    public static readonly ColorSpaceUsage Force = new("FORCE");

    public static readonly ColorSpaceUsage Fallback = new("FALLBACK");

    public TResult Match<TResult>(Func<TResult> onForce, Func<TResult> onFallback, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Force => onForce(),
            _ when this == Fallback => onFallback(),
            _ => otherwise(Value)
        };

    public void Match(Action onForce, Action onFallback, Action<string> otherwise)
    {
        if (this == Force) onForce();
        else if (this == Fallback) onFallback();
        else otherwise(Value);
    }
}
