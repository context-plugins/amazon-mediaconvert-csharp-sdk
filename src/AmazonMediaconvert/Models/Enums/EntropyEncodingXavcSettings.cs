using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Optional. Choose a specific entropy encoding mode only when you want to override XAVC recommendations. If you choose the value auto, MediaConvert uses the mode that the XAVC file format specifies given this output's operating point.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EntropyEncodingXavcSettings>))]
public sealed class EntropyEncodingXavcSettings : OpenStringEnum<EntropyEncodingXavcSettings>
{
    private EntropyEncodingXavcSettings(string value) : base(value)
    {
    }

    public static readonly EntropyEncodingXavcSettings Auto = new("AUTO");

    public static readonly EntropyEncodingXavcSettings Cabac = new("CABAC");

    public static readonly EntropyEncodingXavcSettings Cavlc = new("CAVLC");

    public TResult Match<TResult>(Func<TResult> onAuto,
        Func<TResult> onCabac,
        Func<TResult> onCavlc,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Auto => onAuto(),
            _ when this == Cabac => onCabac(),
            _ when this == Cavlc => onCavlc(),
            _ => otherwise(Value)
        };

    public void Match(Action onAuto, Action onCabac, Action onCavlc, Action<string> otherwise)
    {
        if (this == Auto) onAuto();
        else if (this == Cabac) onCabac();
        else if (this == Cavlc) onCavlc();
        else otherwise(Value);
    }
}
