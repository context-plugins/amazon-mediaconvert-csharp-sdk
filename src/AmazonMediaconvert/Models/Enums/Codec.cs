using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Choose the audio codec for this output. Note that the option passthrough applies only to Dolby Digital, Dolby Digital Plus, AAC LC, AAC HEV1, and AAC HEV2 audio inputs. Make sure that you choose a codec that's supported with your output container: https://docs.aws.amazon.com/mediaconvert/latest/ug/reference-codecs-containers.html#reference-codecs-containers-output-audio For audio-only outputs, make sure that both your input audio codec and your output audio codec are supported for audio-only workflows. For more information, see: https://docs.aws.amazon.com/mediaconvert/latest/ug/reference-code
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Codec>))]
public sealed class Codec : OpenStringEnum<Codec>
{
    private Codec(string value) : base(value)
    {
    }

    public static readonly Codec Aac = new("AAC");

    public static readonly Codec Mp2 = new("MP2");

    public static readonly Codec Mp3 = new("MP3");

    public static readonly Codec Wav = new("WAV");

    public static readonly Codec Aiff = new("AIFF");

    public static readonly Codec Ac3 = new("AC3");

    public static readonly Codec Ac4 = new("AC4");

    public static readonly Codec Eac3 = new("EAC3");

    public static readonly Codec Eac3Atmos = new("EAC3_ATMOS");

    public static readonly Codec Vorbis = new("VORBIS");

    public static readonly Codec Opus = new("OPUS");

    public static readonly Codec Passthrough = new("PASSTHROUGH");

    public static readonly Codec Flac = new("FLAC");

    public TResult Match<TResult>(Func<TResult> onAac,
        Func<TResult> onMp2,
        Func<TResult> onMp3,
        Func<TResult> onWav,
        Func<TResult> onAiff,
        Func<TResult> onAc3,
        Func<TResult> onAc4,
        Func<TResult> onEac3,
        Func<TResult> onEac3Atmos,
        Func<TResult> onVorbis,
        Func<TResult> onOpus,
        Func<TResult> onPassthrough,
        Func<TResult> onFlac,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Aac => onAac(),
            _ when this == Mp2 => onMp2(),
            _ when this == Mp3 => onMp3(),
            _ when this == Wav => onWav(),
            _ when this == Aiff => onAiff(),
            _ when this == Ac3 => onAc3(),
            _ when this == Ac4 => onAc4(),
            _ when this == Eac3 => onEac3(),
            _ when this == Eac3Atmos => onEac3Atmos(),
            _ when this == Vorbis => onVorbis(),
            _ when this == Opus => onOpus(),
            _ when this == Passthrough => onPassthrough(),
            _ when this == Flac => onFlac(),
            _ => otherwise(Value)
        };

    public void Match(Action onAac,
        Action onMp2,
        Action onMp3,
        Action onWav,
        Action onAiff,
        Action onAc3,
        Action onAc4,
        Action onEac3,
        Action onEac3Atmos,
        Action onVorbis,
        Action onOpus,
        Action onPassthrough,
        Action onFlac,
        Action<string> otherwise)
    {
        if (this == Aac) onAac();
        else if (this == Mp2) onMp2();
        else if (this == Mp3) onMp3();
        else if (this == Wav) onWav();
        else if (this == Aiff) onAiff();
        else if (this == Ac3) onAc3();
        else if (this == Ac4) onAc4();
        else if (this == Eac3) onEac3();
        else if (this == Eac3Atmos) onEac3Atmos();
        else if (this == Vorbis) onVorbis();
        else if (this == Opus) onOpus();
        else if (this == Passthrough) onPassthrough();
        else if (this == Flac) onFlac();
        else otherwise(Value);
    }
}
