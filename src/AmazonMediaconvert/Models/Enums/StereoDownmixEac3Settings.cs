using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Choose how the service does stereo downmixing. This setting only applies if you keep the default value of 3/2 - L, R, C, Ls, Rs for the setting Coding mode. If you choose a different value for Coding mode, the service ignores Stereo downmix.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StereoDownmixEac3Settings>))]
public sealed class StereoDownmixEac3Settings : OpenStringEnum<StereoDownmixEac3Settings>
{
    private StereoDownmixEac3Settings(string value) : base(value)
    {
    }

    public static readonly StereoDownmixEac3Settings NotIndicated = new("NOT_INDICATED");

    public static readonly StereoDownmixEac3Settings LoRo = new("LO_RO");

    public static readonly StereoDownmixEac3Settings LtRt = new("LT_RT");

    public static readonly StereoDownmixEac3Settings Dpl2 = new("DPL2");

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
