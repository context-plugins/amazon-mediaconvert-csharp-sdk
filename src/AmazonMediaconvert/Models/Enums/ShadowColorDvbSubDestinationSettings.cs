using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the color of the shadow cast by the captions. Leave Shadow color blank and set Style passthrough to enabled to use the shadow color data from your input captions, if present. Within your job settings, all of your DVB-Sub settings must be identical.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ShadowColorDvbSubDestinationSettings>))]
public sealed class ShadowColorDvbSubDestinationSettings : OpenStringEnum<ShadowColorDvbSubDestinationSettings>
{
    private ShadowColorDvbSubDestinationSettings(string value) : base(value)
    {
    }

    public static readonly ShadowColorDvbSubDestinationSettings None = new("NONE");

    public static readonly ShadowColorDvbSubDestinationSettings Black = new("BLACK");

    public static readonly ShadowColorDvbSubDestinationSettings White = new("WHITE");

    public static readonly ShadowColorDvbSubDestinationSettings Auto = new("AUTO");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onBlack,
        Func<TResult> onWhite,
        Func<TResult> onAuto,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Black => onBlack(),
            _ when this == White => onWhite(),
            _ when this == Auto => onAuto(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onBlack, Action onWhite, Action onAuto, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Black) onBlack();
        else if (this == White) onWhite();
        else if (this == Auto) onAuto();
        else otherwise(Value);
    }
}
