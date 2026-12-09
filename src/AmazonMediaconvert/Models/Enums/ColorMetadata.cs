using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Choose Insert for this setting to include color metadata in this output. Choose Ignore to exclude color metadata from this output. If you don't specify a value, the service sets this to Insert by default.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ColorMetadata>))]
public sealed class ColorMetadata : OpenStringEnum<ColorMetadata>
{
    private ColorMetadata(string value) : base(value)
    {
    }

    public static readonly ColorMetadata Ignore = new("IGNORE");

    public static readonly ColorMetadata Insert = new("INSERT");

    public TResult Match<TResult>(Func<TResult> onIgnore, Func<TResult> onInsert, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ignore => onIgnore(),
            _ when this == Insert => onInsert(),
            _ => otherwise(Value)
        };

    public void Match(Action onIgnore, Action onInsert, Action<string> otherwise)
    {
        if (this == Ignore) onIgnore();
        else if (this == Insert) onInsert();
        else otherwise(Value);
    }
}
