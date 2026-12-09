using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Use Intra DC precision to set quantization precision for intra-block DC coefficients. If you choose the value auto, the service will automatically select the precision based on the per-frame compression ratio.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IntraDcPrecision>))]
public sealed class IntraDcPrecision : OpenStringEnum<IntraDcPrecision>
{
    private IntraDcPrecision(string value) : base(value)
    {
    }

    public static readonly IntraDcPrecision Auto = new("AUTO");

    public static readonly IntraDcPrecision IntraDcPrecision8 = new("INTRA_DC_PRECISION_8");

    public static readonly IntraDcPrecision IntraDcPrecision9 = new("INTRA_DC_PRECISION_9");

    public static readonly IntraDcPrecision IntraDcPrecision10 = new("INTRA_DC_PRECISION_10");

    public static readonly IntraDcPrecision IntraDcPrecision11 = new("INTRA_DC_PRECISION_11");

    public TResult Match<TResult>(Func<TResult> onAuto,
        Func<TResult> onIntraDcPrecision8,
        Func<TResult> onIntraDcPrecision9,
        Func<TResult> onIntraDcPrecision10,
        Func<TResult> onIntraDcPrecision11,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Auto => onAuto(),
            _ when this == IntraDcPrecision8 => onIntraDcPrecision8(),
            _ when this == IntraDcPrecision9 => onIntraDcPrecision9(),
            _ when this == IntraDcPrecision10 => onIntraDcPrecision10(),
            _ when this == IntraDcPrecision11 => onIntraDcPrecision11(),
            _ => otherwise(Value)
        };

    public void Match(Action onAuto,
        Action onIntraDcPrecision8,
        Action onIntraDcPrecision9,
        Action onIntraDcPrecision10,
        Action onIntraDcPrecision11,
        Action<string> otherwise)
    {
        if (this == Auto) onAuto();
        else if (this == IntraDcPrecision8) onIntraDcPrecision8();
        else if (this == IntraDcPrecision9) onIntraDcPrecision9();
        else if (this == IntraDcPrecision10) onIntraDcPrecision10();
        else if (this == IntraDcPrecision11) onIntraDcPrecision11();
        else otherwise(Value);
    }
}
