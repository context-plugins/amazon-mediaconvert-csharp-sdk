using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// H.264 Profile. High 4:2:2 and 10-bit profiles are only available with the AVC-I License.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodecProfileH264Settings>))]
public sealed class CodecProfileH264Settings : OpenStringEnum<CodecProfileH264Settings>
{
    private CodecProfileH264Settings(string value) : base(value)
    {
    }

    public static readonly CodecProfileH264Settings Baseline = new("BASELINE");

    public static readonly CodecProfileH264Settings High = new("HIGH");

    public static readonly CodecProfileH264Settings High10Bit = new("HIGH_10BIT");

    public static readonly CodecProfileH264Settings High422 = new("HIGH_422");

    public static readonly CodecProfileH264Settings High42210Bit = new("HIGH_422_10BIT");

    public static readonly CodecProfileH264Settings Main = new("MAIN");

    public TResult Match<TResult>(Func<TResult> onBaseline,
        Func<TResult> onHigh,
        Func<TResult> onHigh10Bit,
        Func<TResult> onHigh422,
        Func<TResult> onHigh42210Bit,
        Func<TResult> onMain,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Baseline => onBaseline(),
            _ when this == High => onHigh(),
            _ when this == High10Bit => onHigh10Bit(),
            _ when this == High422 => onHigh422(),
            _ when this == High42210Bit => onHigh42210Bit(),
            _ when this == Main => onMain(),
            _ => otherwise(Value)
        };

    public void Match(Action onBaseline,
        Action onHigh,
        Action onHigh10Bit,
        Action onHigh422,
        Action onHigh42210Bit,
        Action onMain,
        Action<string> otherwise)
    {
        if (this == Baseline) onBaseline();
        else if (this == High) onHigh();
        else if (this == High10Bit) onHigh10Bit();
        else if (this == High422) onHigh422();
        else if (this == High42210Bit) onHigh42210Bit();
        else if (this == Main) onMain();
        else otherwise(Value);
    }
}
