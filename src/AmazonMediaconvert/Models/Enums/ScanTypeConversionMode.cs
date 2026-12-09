using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Use this setting for interlaced outputs, when your output frame rate is half of your input frame rate. In this situation, choose Optimized interlacing to create a better quality interlaced output. In this case, each progressive frame from the input corresponds to an interlaced field in the output. Keep the default value, Basic interlacing, for all other output frame rates. With basic interlacing, MediaConvert performs any frame rate conversion first and then interlaces the frames. When you choose Optimized interlacing and you set your output frame rate to a value that isn't suitable for optimi
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScanTypeConversionMode>))]
public sealed class ScanTypeConversionMode : OpenStringEnum<ScanTypeConversionMode>
{
    private ScanTypeConversionMode(string value) : base(value)
    {
    }

    public static readonly ScanTypeConversionMode Interlaced = new("INTERLACED");

    public static readonly ScanTypeConversionMode InterlacedOptimize = new("INTERLACED_OPTIMIZE");

    public TResult Match<TResult>(Func<TResult> onInterlaced,
        Func<TResult> onInterlacedOptimize,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Interlaced => onInterlaced(),
            _ when this == InterlacedOptimize => onInterlacedOptimize(),
            _ => otherwise(Value)
        };

    public void Match(Action onInterlaced, Action onInterlacedOptimize, Action<string> otherwise)
    {
        if (this == Interlaced) onInterlaced();
        else if (this == InterlacedOptimize) onInterlacedOptimize();
        else otherwise(Value);
    }
}
