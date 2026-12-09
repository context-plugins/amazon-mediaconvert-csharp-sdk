using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// The codec of the audio or video track, or caption format of the data track.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodecTrack>))]
public sealed class CodecTrack : OpenStringEnum<CodecTrack>
{
    private CodecTrack(string value) : base(value)
    {
    }

    public static readonly CodecTrack Unknown = new("UNKNOWN");

    public static readonly CodecTrack Aac = new("AAC");

    public static readonly CodecTrack Ac3 = new("AC3");

    public static readonly CodecTrack Amr = new("AMR");

    public static readonly CodecTrack Eac3 = new("EAC3");

    public static readonly CodecTrack Flac = new("FLAC");

    public static readonly CodecTrack Mp2 = new("MP2");

    public static readonly CodecTrack Mp3 = new("MP3");

    public static readonly CodecTrack Opus = new("OPUS");

    public static readonly CodecTrack Pcm = new("PCM");

    public static readonly CodecTrack Vorbis = new("VORBIS");

    public static readonly CodecTrack Wma = new("WMA");

    public static readonly CodecTrack Wma2 = new("WMA2");

    public static readonly CodecTrack Wmapro = new("WMAPRO");

    public static readonly CodecTrack Av1 = new("AV1");

    public static readonly CodecTrack Avc = new("AVC");

    public static readonly CodecTrack Dv = new("DV");

    public static readonly CodecTrack H263 = new("H263");

    public static readonly CodecTrack Hevc = new("HEVC");

    public static readonly CodecTrack Jpeg2000 = new("JPEG2000");

    public static readonly CodecTrack Mjpeg = new("MJPEG");

    public static readonly CodecTrack Mpeg1 = new("MPEG1");

    public static readonly CodecTrack Mp4V = new("MP4V");

    public static readonly CodecTrack Mpeg2 = new("MPEG2");

    public static readonly CodecTrack Prores = new("PRORES");

    public static readonly CodecTrack Qtrle = new("QTRLE");

    public static readonly CodecTrack Theora = new("THEORA");

    public static readonly CodecTrack Uncompressed = new("UNCOMPRESSED");

    public static readonly CodecTrack Vc1 = new("VC1");

    public static readonly CodecTrack Vc3 = new("VC3");

    public static readonly CodecTrack Vfw = new("VFW");

    public static readonly CodecTrack Vp8 = new("VP8");

    public static readonly CodecTrack Vp9 = new("VP9");

    public static readonly CodecTrack C608 = new("C608");

    public static readonly CodecTrack C708 = new("C708");

    public static readonly CodecTrack Webvtt = new("WEBVTT");

    public TResult Match<TResult>(Func<TResult> onUnknown,
        Func<TResult> onAac,
        Func<TResult> onAc3,
        Func<TResult> onAmr,
        Func<TResult> onEac3,
        Func<TResult> onFlac,
        Func<TResult> onMp2,
        Func<TResult> onMp3,
        Func<TResult> onOpus,
        Func<TResult> onPcm,
        Func<TResult> onVorbis,
        Func<TResult> onWma,
        Func<TResult> onWma2,
        Func<TResult> onWmapro,
        Func<TResult> onAv1,
        Func<TResult> onAvc,
        Func<TResult> onDv,
        Func<TResult> onH263,
        Func<TResult> onHevc,
        Func<TResult> onJpeg2000,
        Func<TResult> onMjpeg,
        Func<TResult> onMpeg1,
        Func<TResult> onMp4V,
        Func<TResult> onMpeg2,
        Func<TResult> onProres,
        Func<TResult> onQtrle,
        Func<TResult> onTheora,
        Func<TResult> onUncompressed,
        Func<TResult> onVc1,
        Func<TResult> onVc3,
        Func<TResult> onVfw,
        Func<TResult> onVp8,
        Func<TResult> onVp9,
        Func<TResult> onC608,
        Func<TResult> onC708,
        Func<TResult> onWebvtt,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unknown => onUnknown(),
            _ when this == Aac => onAac(),
            _ when this == Ac3 => onAc3(),
            _ when this == Amr => onAmr(),
            _ when this == Eac3 => onEac3(),
            _ when this == Flac => onFlac(),
            _ when this == Mp2 => onMp2(),
            _ when this == Mp3 => onMp3(),
            _ when this == Opus => onOpus(),
            _ when this == Pcm => onPcm(),
            _ when this == Vorbis => onVorbis(),
            _ when this == Wma => onWma(),
            _ when this == Wma2 => onWma2(),
            _ when this == Wmapro => onWmapro(),
            _ when this == Av1 => onAv1(),
            _ when this == Avc => onAvc(),
            _ when this == Dv => onDv(),
            _ when this == H263 => onH263(),
            _ when this == Hevc => onHevc(),
            _ when this == Jpeg2000 => onJpeg2000(),
            _ when this == Mjpeg => onMjpeg(),
            _ when this == Mpeg1 => onMpeg1(),
            _ when this == Mp4V => onMp4V(),
            _ when this == Mpeg2 => onMpeg2(),
            _ when this == Prores => onProres(),
            _ when this == Qtrle => onQtrle(),
            _ when this == Theora => onTheora(),
            _ when this == Uncompressed => onUncompressed(),
            _ when this == Vc1 => onVc1(),
            _ when this == Vc3 => onVc3(),
            _ when this == Vfw => onVfw(),
            _ when this == Vp8 => onVp8(),
            _ when this == Vp9 => onVp9(),
            _ when this == C608 => onC608(),
            _ when this == C708 => onC708(),
            _ when this == Webvtt => onWebvtt(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnknown,
        Action onAac,
        Action onAc3,
        Action onAmr,
        Action onEac3,
        Action onFlac,
        Action onMp2,
        Action onMp3,
        Action onOpus,
        Action onPcm,
        Action onVorbis,
        Action onWma,
        Action onWma2,
        Action onWmapro,
        Action onAv1,
        Action onAvc,
        Action onDv,
        Action onH263,
        Action onHevc,
        Action onJpeg2000,
        Action onMjpeg,
        Action onMpeg1,
        Action onMp4V,
        Action onMpeg2,
        Action onProres,
        Action onQtrle,
        Action onTheora,
        Action onUncompressed,
        Action onVc1,
        Action onVc3,
        Action onVfw,
        Action onVp8,
        Action onVp9,
        Action onC608,
        Action onC708,
        Action onWebvtt,
        Action<string> otherwise)
    {
        if (this == Unknown) onUnknown();
        else if (this == Aac) onAac();
        else if (this == Ac3) onAc3();
        else if (this == Amr) onAmr();
        else if (this == Eac3) onEac3();
        else if (this == Flac) onFlac();
        else if (this == Mp2) onMp2();
        else if (this == Mp3) onMp3();
        else if (this == Opus) onOpus();
        else if (this == Pcm) onPcm();
        else if (this == Vorbis) onVorbis();
        else if (this == Wma) onWma();
        else if (this == Wma2) onWma2();
        else if (this == Wmapro) onWmapro();
        else if (this == Av1) onAv1();
        else if (this == Avc) onAvc();
        else if (this == Dv) onDv();
        else if (this == H263) onH263();
        else if (this == Hevc) onHevc();
        else if (this == Jpeg2000) onJpeg2000();
        else if (this == Mjpeg) onMjpeg();
        else if (this == Mpeg1) onMpeg1();
        else if (this == Mp4V) onMp4V();
        else if (this == Mpeg2) onMpeg2();
        else if (this == Prores) onProres();
        else if (this == Qtrle) onQtrle();
        else if (this == Theora) onTheora();
        else if (this == Uncompressed) onUncompressed();
        else if (this == Vc1) onVc1();
        else if (this == Vc3) onVc3();
        else if (this == Vfw) onVfw();
        else if (this == Vp8) onVp8();
        else if (this == Vp9) onVp9();
        else if (this == C608) onC608();
        else if (this == C708) onC708();
        else if (this == Webvtt) onWebvtt();
        else otherwise(Value);
    }
}
