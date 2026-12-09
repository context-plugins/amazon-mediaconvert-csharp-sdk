using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Choose the preferred stereo downmix method. This setting tells the decoder how to downmix multi-channel audio to stereo during playback.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StereoDownmix>))]
public sealed class StereoDownmix : OpenStringEnum<StereoDownmix>
{
    private StereoDownmix(string value) : base(value)
    {
    }

    public static readonly StereoDownmix NotIndicated = new("NOT_INDICATED");

    public static readonly StereoDownmix LoRo = new("LO_RO");

    public static readonly StereoDownmix LtRt = new("LT_RT");

    public static readonly StereoDownmix Dpl2 = new("DPL2");

    public TResult Match<TResult>(Func<TResult> onNotIndicated,
        Func<TResult> onLoRo,
        Func<TResult> onLtRt,
        Func<TResult> onDpl2,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NotIndicated => onNotIndicated(),
            _ when this == LoRo => onLoRo(),
            _ when this == LtRt => onLtRt(),
            _ when this == Dpl2 => onDpl2(),
            _ => otherwise(Value)
        };

    public void Match(Action onNotIndicated, Action onLoRo, Action onLtRt, Action onDpl2, Action<string> otherwise)
    {
        if (this == NotIndicated) onNotIndicated();
        else if (this == LoRo) onLoRo();
        else if (this == LtRt) onLtRt();
        else if (this == Dpl2) onDpl2();
        else otherwise(Value);
    }
}
