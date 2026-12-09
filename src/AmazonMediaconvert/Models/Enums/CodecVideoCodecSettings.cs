using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specifies the video codec. This must be equal to one of the enum values defined by the object VideoCodec. To passthrough the video stream of your input without any video encoding: Choose Passthrough. More information about passthrough codec support and job settings requirements, see: https://docs.aws.amazon.com/mediaconvert/latest/ug/video-passthrough-feature-restrictions.html
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodecVideoCodecSettings>))]
public sealed class CodecVideoCodecSettings : OpenStringEnum<CodecVideoCodecSettings>
{
    private CodecVideoCodecSettings(string value) : base(value)
    {
    }

    public static readonly CodecVideoCodecSettings Av1 = new("AV1");

    public static readonly CodecVideoCodecSettings AvcIntra = new("AVC_INTRA");

    public static readonly CodecVideoCodecSettings FrameCapture = new("FRAME_CAPTURE");

    public static readonly CodecVideoCodecSettings Gif = new("GIF");

    public static readonly CodecVideoCodecSettings H264 = new("H_264");

    public static readonly CodecVideoCodecSettings H265 = new("H_265");

    public static readonly CodecVideoCodecSettings Mpeg2 = new("MPEG2");

    public static readonly CodecVideoCodecSettings Passthrough = new("PASSTHROUGH");

    public static readonly CodecVideoCodecSettings Prores = new("PRORES");

    public static readonly CodecVideoCodecSettings Uncompressed = new("UNCOMPRESSED");

    public static readonly CodecVideoCodecSettings Vc3 = new("VC3");

    public static readonly CodecVideoCodecSettings Vp8 = new("VP8");

    public static readonly CodecVideoCodecSettings Vp9 = new("VP9");

    public static readonly CodecVideoCodecSettings Xavc = new("XAVC");

    public TResult Match<TResult>(Func<TResult> onAv1,
        Func<TResult> onAvcIntra,
        Func<TResult> onFrameCapture,
        Func<TResult> onGif,
        Func<TResult> onH264,
        Func<TResult> onH265,
        Func<TResult> onMpeg2,
        Func<TResult> onPassthrough,
        Func<TResult> onProres,
        Func<TResult> onUncompressed,
        Func<TResult> onVc3,
        Func<TResult> onVp8,
        Func<TResult> onVp9,
        Func<TResult> onXavc,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Av1 => onAv1(),
            _ when this == AvcIntra => onAvcIntra(),
            _ when this == FrameCapture => onFrameCapture(),
            _ when this == Gif => onGif(),
            _ when this == H264 => onH264(),
            _ when this == H265 => onH265(),
            _ when this == Mpeg2 => onMpeg2(),
            _ when this == Passthrough => onPassthrough(),
            _ when this == Prores => onProres(),
            _ when this == Uncompressed => onUncompressed(),
            _ when this == Vc3 => onVc3(),
            _ when this == Vp8 => onVp8(),
            _ when this == Vp9 => onVp9(),
            _ when this == Xavc => onXavc(),
            _ => otherwise(Value)
        };

    public void Match(Action onAv1,
        Action onAvcIntra,
        Action onFrameCapture,
        Action onGif,
        Action onH264,
        Action onH265,
        Action onMpeg2,
        Action onPassthrough,
        Action onProres,
        Action onUncompressed,
        Action onVc3,
        Action onVp8,
        Action onVp9,
        Action onXavc,
        Action<string> otherwise)
    {
        if (this == Av1) onAv1();
        else if (this == AvcIntra) onAvcIntra();
        else if (this == FrameCapture) onFrameCapture();
        else if (this == Gif) onGif();
        else if (this == H264) onH264();
        else if (this == H265) onH265();
        else if (this == Mpeg2) onMpeg2();
        else if (this == Passthrough) onPassthrough();
        else if (this == Prores) onProres();
        else if (this == Uncompressed) onUncompressed();
        else if (this == Vc3) onVc3();
        else if (this == Vp8) onVp8();
        else if (this == Vp9) onVp9();
        else if (this == Xavc) onXavc();
        else otherwise(Value);
    }
}
