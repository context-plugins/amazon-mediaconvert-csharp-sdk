using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Always keep the default value (SELF_CONTAINED) for this setting.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Reference>))]
public sealed class Reference : OpenStringEnum<Reference>
{
    private Reference(string value) : base(value)
    {
    }

    public static readonly Reference SelfContained = new("SELF_CONTAINED");

    public static readonly Reference External = new("EXTERNAL");

    public TResult Match<TResult>(Func<TResult> onSelfContained,
        Func<TResult> onExternal,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SelfContained => onSelfContained(),
            _ when this == External => onExternal(),
            _ => otherwise(Value)
        };

    public void Match(Action onSelfContained, Action onExternal, Action<string> otherwise)
    {
        if (this == SelfContained) onSelfContained();
        else if (this == External) onExternal();
        else otherwise(Value);
    }
}
