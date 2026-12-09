using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// A preset can be of two types: system or custom. System or built-in preset can't be modified or deleted by the user.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAwsElementalMediaConvertPresetsApi>))]
public sealed class TypeAwsElementalMediaConvertPresetsApi : OpenStringEnum<TypeAwsElementalMediaConvertPresetsApi>
{
    private TypeAwsElementalMediaConvertPresetsApi(string value) : base(value)
    {
    }

    public static readonly TypeAwsElementalMediaConvertPresetsApi System = new("SYSTEM");

    public static readonly TypeAwsElementalMediaConvertPresetsApi Custom = new("CUSTOM");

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
