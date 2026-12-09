using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Whether a Dolby Vision component is present in the track.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EnhancementLayer>))]
public sealed class EnhancementLayer : OpenStringEnum<EnhancementLayer>
{
    private EnhancementLayer(string value) : base(value)
    {
    }

    public static readonly EnhancementLayer Present = new("PRESENT");

    public static readonly EnhancementLayer Absent = new("ABSENT");

    public TResult Match<TResult>(Func<TResult> onPresent, Func<TResult> onAbsent, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Present => onPresent(),
            _ when this == Absent => onAbsent(),
            _ => otherwise(Value)
        };

    public void Match(Action onPresent, Action onAbsent, Action<string> otherwise)
    {
        if (this == Present) onPresent();
        else if (this == Absent) onAbsent();
        else otherwise(Value);
    }
}
