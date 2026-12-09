using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// A job template can be of two types: system or custom. System or built-in job templates can't be modified or deleted by the user.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeJobTemplate>))]
public sealed class TypeJobTemplate : OpenStringEnum<TypeJobTemplate>
{
    private TypeJobTemplate(string value) : base(value)
    {
    }

    public static readonly TypeJobTemplate System = new("SYSTEM");

    public static readonly TypeJobTemplate Custom = new("CUSTOM");

    public TResult Match<TResult>(Func<TResult> onSystem, Func<TResult> onCustom, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == System => onSystem(),
            _ when this == Custom => onCustom(),
            _ => otherwise(Value)
        };

    public void Match(Action onSystem, Action onCustom, Action<string> otherwise)
    {
        if (this == System) onSystem();
        else if (this == Custom) onCustom();
        else otherwise(Value);
    }
}
