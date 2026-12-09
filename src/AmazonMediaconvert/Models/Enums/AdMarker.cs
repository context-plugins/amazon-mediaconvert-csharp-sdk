using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AdMarker>))]
public sealed class AdMarker : OpenStringEnum<AdMarker>
{
    private AdMarker(string value) : base(value)
    {
    }

    public static readonly AdMarker Elemental = new("ELEMENTAL");

    public static readonly AdMarker ElementalScte35 = new("ELEMENTAL_SCTE35");

    public TResult Match<TResult>(Func<TResult> onElemental,
        Func<TResult> onElementalScte35,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Elemental => onElemental(),
            _ when this == ElementalScte35 => onElementalScte35(),
            _ => otherwise(Value)
        };

    public void Match(Action onElemental, Action onElementalScte35, Action<string> otherwise)
    {
        if (this == Elemental) onElemental();
        else if (this == ElementalScte35) onElementalScte35();
        else otherwise(Value);
    }
}
