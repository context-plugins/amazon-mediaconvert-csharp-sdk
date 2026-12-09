using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify which SPEKE version 2.0 audio preset MediaConvert uses to request content keys from your SPEKE server. For more information, see: https://docs.aws.amazon.com/mediaconvert/latest/ug/drm-content-speke-v2-presets.html To encrypt to your audio outputs, choose from the following: Audio preset 1, Audio preset 2, or Audio preset 3. To encrypt your audio outputs, using the same content key for both your audio and video outputs: Choose Shared. When you do, you must also set SPEKE v2.0 video preset to Shared. To not encrypt your audio outputs: Choose Unencrypted. When you do, to encrypt your vid
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SpekeAudioPreset>))]
public sealed class SpekeAudioPreset : OpenStringEnum<SpekeAudioPreset>
{
    private SpekeAudioPreset(string value) : base(value)
    {
    }

    public static readonly SpekeAudioPreset PresetAudio1 = new("PRESET_AUDIO_1");

    public static readonly SpekeAudioPreset PresetAudio2 = new("PRESET_AUDIO_2");

    public static readonly SpekeAudioPreset PresetAudio3 = new("PRESET_AUDIO_3");

    public static readonly SpekeAudioPreset Shared = new("SHARED");

    public static readonly SpekeAudioPreset Unencrypted = new("UNENCRYPTED");

    public TResult Match<TResult>(Func<TResult> onPresetAudio1,
        Func<TResult> onPresetAudio2,
        Func<TResult> onPresetAudio3,
        Func<TResult> onShared,
        Func<TResult> onUnencrypted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PresetAudio1 => onPresetAudio1(),
            _ when this == PresetAudio2 => onPresetAudio2(),
            _ when this == PresetAudio3 => onPresetAudio3(),
            _ when this == Shared => onShared(),
            _ when this == Unencrypted => onUnencrypted(),
            _ => otherwise(Value)
        };

    public void Match(Action onPresetAudio1,
        Action onPresetAudio2,
        Action onPresetAudio3,
        Action onShared,
        Action onUnencrypted,
        Action<string> otherwise)
    {
        if (this == PresetAudio1) onPresetAudio1();
        else if (this == PresetAudio2) onPresetAudio2();
        else if (this == PresetAudio3) onPresetAudio3();
        else if (this == Shared) onShared();
        else if (this == Unencrypted) onUnencrypted();
        else otherwise(Value);
    }
}
