using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Choose how the service meters the loudness of your audio.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MeteringMode>))]
public sealed class MeteringMode : OpenStringEnum<MeteringMode>
{
    private MeteringMode(string value) : base(value)
    {
    }

    public static readonly MeteringMode LeqA = new("LEQ_A");

    public static readonly MeteringMode ItuBs17701 = new("ITU_BS_1770_1");

    public static readonly MeteringMode ItuBs17702 = new("ITU_BS_1770_2");

    public static readonly MeteringMode ItuBs17703 = new("ITU_BS_1770_3");

    public static readonly MeteringMode ItuBs17704 = new("ITU_BS_1770_4");

    public TResult Match<TResult>(Func<TResult> onLeqA,
        Func<TResult> onItuBs17701,
        Func<TResult> onItuBs17702,
        Func<TResult> onItuBs17703,
        Func<TResult> onItuBs17704,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LeqA => onLeqA(),
            _ when this == ItuBs17701 => onItuBs17701(),
            _ when this == ItuBs17702 => onItuBs17702(),
            _ when this == ItuBs17703 => onItuBs17703(),
            _ when this == ItuBs17704 => onItuBs17704(),
            _ => otherwise(Value)
        };

    public void Match(Action onLeqA,
        Action onItuBs17701,
        Action onItuBs17702,
        Action onItuBs17703,
        Action onItuBs17704,
        Action<string> otherwise)
    {
        if (this == LeqA) onLeqA();
        else if (this == ItuBs17701) onItuBs17701();
        else if (this == ItuBs17702) onItuBs17702();
        else if (this == ItuBs17703) onItuBs17703();
        else if (this == ItuBs17704) onItuBs17704();
        else otherwise(Value);
    }
}
