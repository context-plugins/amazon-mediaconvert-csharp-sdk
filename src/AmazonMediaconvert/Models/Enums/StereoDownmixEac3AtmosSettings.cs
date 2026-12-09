using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Choose how the service does stereo downmixing. Default value: Not indicated Related setting: To have MediaConvert use this value, keep the default value, Custom for the setting Downmix control. Otherwise, MediaConvert ignores Stereo downmix.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StereoDownmixEac3AtmosSettings>))]
public sealed class StereoDownmixEac3AtmosSettings : OpenStringEnum<StereoDownmixEac3AtmosSettings>
{
    private StereoDownmixEac3AtmosSettings(string value) : base(value)
    {
    }

    public static readonly StereoDownmixEac3AtmosSettings NotIndicated = new("NOT_INDICATED");

    public static readonly StereoDownmixEac3AtmosSettings Stereo = new("STEREO");

    public static readonly StereoDownmixEac3AtmosSettings Surround = new("SURROUND");

    public static readonly StereoDownmixEac3AtmosSettings Dpl2 = new("DPL2");

    public TResult Match<TResult>(Func<TResult> onNotIndicated,
        Func<TResult> onStereo,
        Func<TResult> onSurround,
        Func<TResult> onDpl2,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NotIndicated => onNotIndicated(),
            _ when this == Stereo => onStereo(),
            _ when this == Surround => onSurround(),
            _ when this == Dpl2 => onDpl2(),
            _ => otherwise(Value)
        };

    public void Match(Action onNotIndicated,
        Action onStereo,
        Action onSurround,
        Action onDpl2,
        Action<string> otherwise)
    {
        if (this == NotIndicated) onNotIndicated();
        else if (this == Stereo) onStereo();
        else if (this == Surround) onSurround();
        else if (this == Dpl2) onDpl2();
        else otherwise(Value);
    }
}
