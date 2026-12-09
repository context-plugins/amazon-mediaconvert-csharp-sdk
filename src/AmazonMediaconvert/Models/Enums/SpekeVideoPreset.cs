using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify which SPEKE version 2.0 video preset MediaConvert uses to request content keys from your SPEKE server. For more information, see: https://docs.aws.amazon.com/mediaconvert/latest/ug/drm-content-speke-v2-presets.html To encrypt to your video outputs, choose from the following: Video preset 1, Video preset 2, Video preset 3, Video preset 4, Video preset 5, Video preset 6, Video preset 7, or Video preset 8. To encrypt your video outputs, using the same content key for both your video and audio outputs: Choose Shared. When you do, you must also set SPEKE v2.0 audio preset to Shared. To not
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SpekeVideoPreset>))]
public sealed class SpekeVideoPreset : OpenStringEnum<SpekeVideoPreset>
{
    private SpekeVideoPreset(string value) : base(value)
    {
    }

    public static readonly SpekeVideoPreset PresetVideo1 = new("PRESET_VIDEO_1");

    public static readonly SpekeVideoPreset PresetVideo2 = new("PRESET_VIDEO_2");

    public static readonly SpekeVideoPreset PresetVideo3 = new("PRESET_VIDEO_3");

    public static readonly SpekeVideoPreset PresetVideo4 = new("PRESET_VIDEO_4");

    public static readonly SpekeVideoPreset PresetVideo5 = new("PRESET_VIDEO_5");

    public static readonly SpekeVideoPreset PresetVideo6 = new("PRESET_VIDEO_6");

    public static readonly SpekeVideoPreset PresetVideo7 = new("PRESET_VIDEO_7");

    public static readonly SpekeVideoPreset PresetVideo8 = new("PRESET_VIDEO_8");

    public static readonly SpekeVideoPreset Shared = new("SHARED");

    public static readonly SpekeVideoPreset Unencrypted = new("UNENCRYPTED");

    public TResult Match<TResult>(Func<TResult> onPresetVideo1,
        Func<TResult> onPresetVideo2,
        Func<TResult> onPresetVideo3,
        Func<TResult> onPresetVideo4,
        Func<TResult> onPresetVideo5,
        Func<TResult> onPresetVideo6,
        Func<TResult> onPresetVideo7,
        Func<TResult> onPresetVideo8,
        Func<TResult> onShared,
        Func<TResult> onUnencrypted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PresetVideo1 => onPresetVideo1(),
            _ when this == PresetVideo2 => onPresetVideo2(),
            _ when this == PresetVideo3 => onPresetVideo3(),
            _ when this == PresetVideo4 => onPresetVideo4(),
            _ when this == PresetVideo5 => onPresetVideo5(),
            _ when this == PresetVideo6 => onPresetVideo6(),
            _ when this == PresetVideo7 => onPresetVideo7(),
            _ when this == PresetVideo8 => onPresetVideo8(),
            _ when this == Shared => onShared(),
            _ when this == Unencrypted => onUnencrypted(),
            _ => otherwise(Value)
        };

    public void Match(Action onPresetVideo1,
        Action onPresetVideo2,
        Action onPresetVideo3,
        Action onPresetVideo4,
        Action onPresetVideo5,
        Action onPresetVideo6,
        Action onPresetVideo7,
        Action onPresetVideo8,
        Action onShared,
        Action onUnencrypted,
        Action<string> otherwise)
    {
        if (this == PresetVideo1) onPresetVideo1();
        else if (this == PresetVideo2) onPresetVideo2();
        else if (this == PresetVideo3) onPresetVideo3();
        else if (this == PresetVideo4) onPresetVideo4();
        else if (this == PresetVideo5) onPresetVideo5();
        else if (this == PresetVideo6) onPresetVideo6();
        else if (this == PresetVideo7) onPresetVideo7();
        else if (this == PresetVideo8) onPresetVideo8();
        else if (this == Shared) onShared();
        else if (this == Unencrypted) onUnencrypted();
        else otherwise(Value);
    }
}
