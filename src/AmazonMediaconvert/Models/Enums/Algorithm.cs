using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Choose one of the following audio normalization algorithms: ITU-R BS.1770-1: Ungated loudness. A measurement of ungated average loudness for an entire piece of content, suitable for measurement of short-form content under ATSC recommendation A/85. Supports up to 5.1 audio channels. ITU-R BS.1770-2: Gated loudness. A measurement of gated average loudness compliant with the requirements of EBU-R128. Supports up to 5.1 audio channels. ITU-R BS.1770-3: Modified peak. The same loudness measurement algorithm as 1770-2, with an updated true peak measurement. ITU-R BS.1770-4: Higher channel count. All
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Algorithm>))]
public sealed class Algorithm : OpenStringEnum<Algorithm>
{
    private Algorithm(string value) : base(value)
    {
    }

    public static readonly Algorithm ItuBs17701 = new("ITU_BS_1770_1");

    public static readonly Algorithm ItuBs17702 = new("ITU_BS_1770_2");

    public static readonly Algorithm ItuBs17703 = new("ITU_BS_1770_3");

    public static readonly Algorithm ItuBs17704 = new("ITU_BS_1770_4");

    public TResult Match<TResult>(Func<TResult> onItuBs17701,
        Func<TResult> onItuBs17702,
        Func<TResult> onItuBs17703,
        Func<TResult> onItuBs17704,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ItuBs17701 => onItuBs17701(),
            _ when this == ItuBs17702 => onItuBs17702(),
            _ when this == ItuBs17703 => onItuBs17703(),
            _ when this == ItuBs17704 => onItuBs17704(),
            _ => otherwise(Value)
        };

    public void Match(Action onItuBs17701,
        Action onItuBs17702,
        Action onItuBs17703,
        Action onItuBs17704,
        Action<string> otherwise)
    {
        if (this == ItuBs17701) onItuBs17701();
        else if (this == ItuBs17702) onItuBs17702();
        else if (this == ItuBs17703) onItuBs17703();
        else if (this == ItuBs17704) onItuBs17704();
        else otherwise(Value);
    }
}
