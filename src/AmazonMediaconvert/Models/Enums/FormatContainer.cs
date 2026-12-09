using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// The format of your media file. For example: MP4, QuickTime (MOV), Matroska (MKV), WebM, MXF, Wave, AVI, MPEG-TS, MPEG-PS, MP3, FLAC, ASF (Windows Media / WMA), OGG, 3GP, 3G2, AAC (raw ADTS), AC-3, or Enhanced AC-3 (E-AC-3). Note that this will be blank if your media file has a format that the MediaConvert Probe operation does not recognize.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FormatContainer>))]
public sealed class FormatContainer : OpenStringEnum<FormatContainer>
{
    private FormatContainer(string value) : base(value)
    {
    }

    public static readonly FormatContainer Mp4 = new("mp4");

    public static readonly FormatContainer Quicktime = new("quicktime");

    public static readonly FormatContainer Matroska = new("matroska");

    public static readonly FormatContainer Webm = new("webm");

    public static readonly FormatContainer Mxf = new("mxf");

    public static readonly FormatContainer Wave = new("wave");

    public static readonly FormatContainer Avi = new("avi");

    public static readonly FormatContainer Mpegts = new("mpegts");

    public static readonly FormatContainer Mpegps = new("mpegps");

    public static readonly FormatContainer Mp3 = new("mp3");

    public static readonly FormatContainer Flac = new("flac");

    public static readonly FormatContainer Asf = new("asf");

    public static readonly FormatContainer Ogg = new("ogg");

    public static readonly FormatContainer ThreeGp = new("three_gp");

    public static readonly FormatContainer ThreeG2 = new("three_g2");

    public static readonly FormatContainer Aac = new("aac");

    public static readonly FormatContainer Ac3 = new("ac3");

    public static readonly FormatContainer Eac3 = new("eac3");

    public TResult Match<TResult>(Func<TResult> onMp4,
        Func<TResult> onQuicktime,
        Func<TResult> onMatroska,
        Func<TResult> onWebm,
        Func<TResult> onMxf,
        Func<TResult> onWave,
        Func<TResult> onAvi,
        Func<TResult> onMpegts,
        Func<TResult> onMpegps,
        Func<TResult> onMp3,
        Func<TResult> onFlac,
        Func<TResult> onAsf,
        Func<TResult> onOgg,
        Func<TResult> onThreeGp,
        Func<TResult> onThreeG2,
        Func<TResult> onAac,
        Func<TResult> onAc3,
        Func<TResult> onEac3,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Mp4 => onMp4(),
            _ when this == Quicktime => onQuicktime(),
            _ when this == Matroska => onMatroska(),
            _ when this == Webm => onWebm(),
            _ when this == Mxf => onMxf(),
            _ when this == Wave => onWave(),
            _ when this == Avi => onAvi(),
            _ when this == Mpegts => onMpegts(),
            _ when this == Mpegps => onMpegps(),
            _ when this == Mp3 => onMp3(),
            _ when this == Flac => onFlac(),
            _ when this == Asf => onAsf(),
            _ when this == Ogg => onOgg(),
            _ when this == ThreeGp => onThreeGp(),
            _ when this == ThreeG2 => onThreeG2(),
            _ when this == Aac => onAac(),
            _ when this == Ac3 => onAc3(),
            _ when this == Eac3 => onEac3(),
            _ => otherwise(Value)
        };

    public void Match(Action onMp4,
        Action onQuicktime,
        Action onMatroska,
        Action onWebm,
        Action onMxf,
        Action onWave,
        Action onAvi,
        Action onMpegts,
        Action onMpegps,
        Action onMp3,
        Action onFlac,
        Action onAsf,
        Action onOgg,
        Action onThreeGp,
        Action onThreeG2,
        Action onAac,
        Action onAc3,
        Action onEac3,
        Action<string> otherwise)
    {
        if (this == Mp4) onMp4();
        else if (this == Quicktime) onQuicktime();
        else if (this == Matroska) onMatroska();
        else if (this == Webm) onWebm();
        else if (this == Mxf) onMxf();
        else if (this == Wave) onWave();
        else if (this == Avi) onAvi();
        else if (this == Mpegts) onMpegts();
        else if (this == Mpegps) onMpegps();
        else if (this == Mp3) onMp3();
        else if (this == Flac) onFlac();
        else if (this == Asf) onAsf();
        else if (this == Ogg) onOgg();
        else if (this == ThreeGp) onThreeGp();
        else if (this == ThreeG2) onThreeG2();
        else if (this == Aac) onAac();
        else if (this == Ac3) onAc3();
        else if (this == Eac3) onEac3();
        else otherwise(Value);
    }
}
