using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// If you are setting up the picture as a tile, you must set this to "disabled". In all other configurations, you typically enter "enabled".
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MvOverPictureBoundaries>))]
public sealed class MvOverPictureBoundaries : OpenStringEnum<MvOverPictureBoundaries>
{
    private MvOverPictureBoundaries(string value) : base(value)
    {
    }

    public static readonly MvOverPictureBoundaries Enabled = new("ENABLED");

    public static readonly MvOverPictureBoundaries Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
