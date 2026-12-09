using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Optional. Ignore this setting unless Nagra support directs you to specify a value. When you don't specify a value here, the Nagra NexGuard library uses its default value.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StrengthNexGuardFileMarkerSettings>))]
public sealed class StrengthNexGuardFileMarkerSettings : OpenStringEnum<StrengthNexGuardFileMarkerSettings>
{
    private StrengthNexGuardFileMarkerSettings(string value) : base(value)
    {
    }

    public static readonly StrengthNexGuardFileMarkerSettings Lightest = new("LIGHTEST");

    public static readonly StrengthNexGuardFileMarkerSettings Lighter = new("LIGHTER");

    public static readonly StrengthNexGuardFileMarkerSettings Default = new("DEFAULT");

    public static readonly StrengthNexGuardFileMarkerSettings Stronger = new("STRONGER");

    public static readonly StrengthNexGuardFileMarkerSettings Strongest = new("STRONGEST");

    public TResult Match<TResult>(Func<TResult> onLightest,
        Func<TResult> onLighter,
        Func<TResult> onDefault,
        Func<TResult> onStronger,
        Func<TResult> onStrongest,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Lightest => onLightest(),
            _ when this == Lighter => onLighter(),
            _ when this == Default => onDefault(),
            _ when this == Stronger => onStronger(),
            _ when this == Strongest => onStrongest(),
            _ => otherwise(Value)
        };

    public void Match(Action onLightest,
        Action onLighter,
        Action onDefault,
        Action onStronger,
        Action onStrongest,
        Action<string> otherwise)
    {
        if (this == Lightest) onLightest();
        else if (this == Lighter) onLighter();
        else if (this == Default) onDefault();
        else if (this == Stronger) onStronger();
        else if (this == Strongest) onStrongest();
        else otherwise(Value);
    }
}
