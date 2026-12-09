using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Set to "padded" to force MediaConvert to add padding to the frame, to obtain a frame that is a whole multiple of the tile size. If you are setting up the picture as a tile, you must enter "padded". In all other configurations, you typically enter "none".
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TilePadding>))]
public sealed class TilePadding : OpenStringEnum<TilePadding>
{
    private TilePadding(string value) : base(value)
    {
    }

    public static readonly TilePadding None = new("NONE");

    public static readonly TilePadding Padded = new("PADDED");

    public TResult Match<TResult>(Func<TResult> onNone, Func<TResult> onPadded, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Padded => onPadded(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onPadded, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Padded) onPadded();
        else otherwise(Value);
    }
}
