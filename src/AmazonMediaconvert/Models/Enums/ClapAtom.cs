using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// When enabled, include 'clap' atom if appropriate for the video output settings.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ClapAtom>))]
public sealed class ClapAtom : OpenStringEnum<ClapAtom>
{
    private ClapAtom(string value) : base(value)
    {
    }

    public static readonly ClapAtom Include = new("INCLUDE");

    public static readonly ClapAtom Exclude = new("EXCLUDE");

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
