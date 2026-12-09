using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify whether to apply input filtering to improve the video quality of your input. To apply filtering depending on your input type and quality: Choose Auto. To apply no filtering: Choose Disable. To apply filtering regardless of your input type and quality: Choose Force. When you do, you must also specify a value for Filter strength.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FilterEnable>))]
public sealed class FilterEnable : OpenStringEnum<FilterEnable>
{
    private FilterEnable(string value) : base(value)
    {
    }

    public static readonly FilterEnable Auto = new("AUTO");

    public static readonly FilterEnable Disable = new("DISABLE");

    public static readonly FilterEnable Force = new("FORCE");

    public TResult Match<TResult>(Func<TResult> onAuto,
        Func<TResult> onDisable,
        Func<TResult> onForce,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Auto => onAuto(),
            _ when this == Disable => onDisable(),
            _ when this == Force => onForce(),
            _ => otherwise(Value)
        };

    public void Match(Action onAuto, Action onDisable, Action onForce, Action<string> otherwise)
    {
        if (this == Auto) onAuto();
        else if (this == Disable) onDisable();
        else if (this == Force) onForce();
        else otherwise(Value);
    }
}
