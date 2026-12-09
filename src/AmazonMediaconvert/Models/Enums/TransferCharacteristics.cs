using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// The color space transfer characteristics of the video track, defining the relationship between linear light values and the encoded signal values. This affects brightness and contrast reproduction.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TransferCharacteristics>))]
public sealed class TransferCharacteristics : OpenStringEnum<TransferCharacteristics>
{
    private TransferCharacteristics(string value) : base(value)
    {
    }

    public static readonly TransferCharacteristics Itu709 = new("ITU_709");

    public static readonly TransferCharacteristics Unspecified = new("UNSPECIFIED");

    public static readonly TransferCharacteristics Reserved = new("RESERVED");

    public static readonly TransferCharacteristics Itu470M = new("ITU_470M");

    public static readonly TransferCharacteristics Itu470Bg = new("ITU_470BG");

    public static readonly TransferCharacteristics Smpte170M = new("SMPTE_170M");

    public static readonly TransferCharacteristics Smpte240M = new("SMPTE_240M");

    public static readonly TransferCharacteristics Linear = new("LINEAR");

    public static readonly TransferCharacteristics Log102 = new("LOG10_2");

    public static readonly TransferCharacteristics Loc1025 = new("LOC10_2_5");

    public static readonly TransferCharacteristics Iec6196624 = new("IEC_61966_2_4");

    public static readonly TransferCharacteristics Itu1361 = new("ITU_1361");

    public static readonly TransferCharacteristics Iec6196621 = new("IEC_61966_2_1");

    public static readonly TransferCharacteristics Itu202010Bit = new("ITU_2020_10bit");

    public static readonly TransferCharacteristics Itu202012Bit = new("ITU_2020_12bit");

    public static readonly TransferCharacteristics Smpte2084 = new("SMPTE_2084");

    public static readonly TransferCharacteristics Smpte4281 = new("SMPTE_428_1");

    public static readonly TransferCharacteristics AribB67 = new("ARIB_B67");

    public static readonly TransferCharacteristics Last = new("LAST");

    public TResult Match<TResult>(Func<TResult> onItu709,
        Func<TResult> onUnspecified,
        Func<TResult> onReserved,
        Func<TResult> onItu470M,
        Func<TResult> onItu470Bg,
        Func<TResult> onSmpte170M,
        Func<TResult> onSmpte240M,
        Func<TResult> onLinear,
        Func<TResult> onLog102,
        Func<TResult> onLoc1025,
        Func<TResult> onIec6196624,
        Func<TResult> onItu1361,
        Func<TResult> onIec6196621,
        Func<TResult> onItu202010Bit,
        Func<TResult> onItu202012Bit,
        Func<TResult> onSmpte2084,
        Func<TResult> onSmpte4281,
        Func<TResult> onAribB67,
        Func<TResult> onLast,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Itu709 => onItu709(),
            _ when this == Unspecified => onUnspecified(),
            _ when this == Reserved => onReserved(),
            _ when this == Itu470M => onItu470M(),
            _ when this == Itu470Bg => onItu470Bg(),
            _ when this == Smpte170M => onSmpte170M(),
            _ when this == Smpte240M => onSmpte240M(),
            _ when this == Linear => onLinear(),
            _ when this == Log102 => onLog102(),
            _ when this == Loc1025 => onLoc1025(),
            _ when this == Iec6196624 => onIec6196624(),
            _ when this == Itu1361 => onItu1361(),
            _ when this == Iec6196621 => onIec6196621(),
            _ when this == Itu202010Bit => onItu202010Bit(),
            _ when this == Itu202012Bit => onItu202012Bit(),
            _ when this == Smpte2084 => onSmpte2084(),
            _ when this == Smpte4281 => onSmpte4281(),
            _ when this == AribB67 => onAribB67(),
            _ when this == Last => onLast(),
            _ => otherwise(Value)
        };

    public void Match(Action onItu709,
        Action onUnspecified,
        Action onReserved,
        Action onItu470M,
        Action onItu470Bg,
        Action onSmpte170M,
        Action onSmpte240M,
        Action onLinear,
        Action onLog102,
        Action onLoc1025,
        Action onIec6196624,
        Action onItu1361,
        Action onIec6196621,
        Action onItu202010Bit,
        Action onItu202012Bit,
        Action onSmpte2084,
        Action onSmpte4281,
        Action onAribB67,
        Action onLast,
        Action<string> otherwise)
    {
        if (this == Itu709) onItu709();
        else if (this == Unspecified) onUnspecified();
        else if (this == Reserved) onReserved();
        else if (this == Itu470M) onItu470M();
        else if (this == Itu470Bg) onItu470Bg();
        else if (this == Smpte170M) onSmpte170M();
        else if (this == Smpte240M) onSmpte240M();
        else if (this == Linear) onLinear();
        else if (this == Log102) onLog102();
        else if (this == Loc1025) onLoc1025();
        else if (this == Iec6196624) onIec6196624();
        else if (this == Itu1361) onItu1361();
        else if (this == Iec6196621) onIec6196621();
        else if (this == Itu202010Bit) onItu202010Bit();
        else if (this == Itu202012Bit) onItu202012Bit();
        else if (this == Smpte2084) onSmpte2084();
        else if (this == Smpte4281) onSmpte4281();
        else if (this == AribB67) onAribB67();
        else if (this == Last) onLast();
        else otherwise(Value);
    }
}
