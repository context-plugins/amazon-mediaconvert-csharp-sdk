using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Optional. Choose the scan line type for this output. If you don't specify a value, MediaConvert will create a progressive output.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InterlaceModeInterlaced>))]
public sealed class InterlaceModeInterlaced : OpenStringEnum<InterlaceModeInterlaced>
{
    private InterlaceModeInterlaced(string value) : base(value)
    {
    }

    public static readonly InterlaceModeInterlaced Interlaced = new("INTERLACED");

    public static readonly InterlaceModeInterlaced Progressive = new("PROGRESSIVE");

    public TResult Match<TResult>(Func<TResult> onInterlaced,
        Func<TResult> onProgressive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Interlaced => onInterlaced(),
            _ when this == Progressive => onProgressive(),
            _ => otherwise(Value)
        };

    public void Match(Action onInterlaced, Action onProgressive, Action<string> otherwise)
    {
        if (this == Interlaced) onInterlaced();
        else if (this == Progressive) onProgressive();
        else otherwise(Value);
    }
}
