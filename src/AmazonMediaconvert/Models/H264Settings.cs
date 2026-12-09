using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Models;

public record H264Settings
{
    /// <summary>
    /// Keep the default value, Auto, for this setting to have MediaConvert automatically apply the best types of quantization for your video content. When you want to apply your quantization settings manually, you must set H264AdaptiveQuantization to a value other than Auto. Use this setting to specify the strength of any adaptive quantization filters that you enable. If you don't want MediaConvert to do any adaptive quantization in this transcode, set Adaptive quantization to Off. Related settings: The value that you choose here applies to the following settings: H264FlickerAdaptiveQuantization, H26
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdaptiveQuantization")]
    public AdaptiveQuantizationH264Settings? AdaptiveQuantization { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BandwidthReductionFilter")]
    public BandwidthReductionFilter? BandwidthReductionFilter { get; init; }

    /// <summary>
    /// Specify the average bitrate in bits per second. Required for VBR and CBR. For MS Smooth outputs, bitrates must be unique when rounded down to the nearest multiple of 1000.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Bitrate")]
    public int? Bitrate { get; init; }

    /// <summary>
    /// Specify an H.264 level that is consistent with your output video settings. If you aren't sure what level to specify, choose Auto.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CodecLevel")]
    public CodecLevel? CodecLevel { get; init; }

    /// <summary>
    /// H.264 Profile. High 4:2:2 and 10-bit profiles are only available with the AVC-I License.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CodecProfile")]
    public CodecProfileH264Settings? CodecProfile { get; init; }

    /// <summary>
    /// Specify whether to allow the number of B-frames in your output GOP structure to vary or not depending on your input video content. To improve the subjective video quality of your output that has high-motion content: Leave blank or keep the default value Adaptive. MediaConvert will use fewer B-frames for high-motion video content than low-motion content. The maximum number of B- frames is limited by the value that you choose for B-frames between reference frames. To use the same number B-frames for all types of content: Choose Static.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DynamicSubGop")]
    public DynamicSubGop? DynamicSubGop { get; init; }

    /// <summary>
    /// Optionally include or suppress markers at the end of your output that signal the end of the video stream. To include end of stream markers: Leave blank or keep the default value, Include. To not include end of stream markers: Choose Suppress. This is useful when your output will be inserted into another stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndOfStreamMarkers")]
    public EndOfStreamMarkers? EndOfStreamMarkers { get; init; }

    /// <summary>
    /// Entropy encoding mode. Use CABAC (must be in Main or High profile) or CAVLC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EntropyEncoding")]
    public EntropyEncoding? EntropyEncoding { get; init; }

    /// <summary>
    /// Enable or disable explicit weighted prediction for the H.264 encoder. Weighted prediction improves compression efficiency for content with fading or brightness changes between frames.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExplicitWeightedPrediction")]
    public ExplicitWeightedPrediction? ExplicitWeightedPrediction { get; init; }

    /// <summary>
    /// The video encoding method for your MPEG-4 AVC output. Keep the default value, PAFF, to have MediaConvert use PAFF encoding for interlaced outputs. Choose Force field to disable PAFF encoding and create separate interlaced fields. Choose MBAFF to disable PAFF and have MediaConvert use MBAFF encoding for interlaced outputs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldEncoding")]
    public FieldEncoding? FieldEncoding { get; init; }

    /// <summary>
    /// Only use this setting when you change the default value, AUTO, for the setting H264AdaptiveQuantization. When you keep all defaults, excluding H264AdaptiveQuantization and all other adaptive quantization from your JSON job specification, MediaConvert automatically applies the best types of quantization for your video content. When you set H264AdaptiveQuantization to a value other than AUTO, the default value for H264FlickerAdaptiveQuantization is Disabled. Change this value to Enabled to reduce I-frame pop. I-frame pop appears as a visual flicker that can arise when the encoder saves bits by c
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FlickerAdaptiveQuantization")]
    public FlickerAdaptiveQuantization? FlickerAdaptiveQuantization { get; init; }

    /// <summary>
    /// If you are using the console, use the Framerate setting to specify the frame rate for this output. If you want to keep the same frame rate as the input video, choose Follow source. If you want to do frame rate conversion, choose a frame rate from the dropdown list or choose Custom. The framerates shown in the dropdown list are decimal approximations of fractions. If you choose Custom, specify your frame rate as a fraction.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FramerateControl")]
    public FramerateControlVariantBgklst? FramerateControl { get; init; }

    /// <summary>
    /// Choose the method that you want MediaConvert to use when increasing or decreasing your video's frame rate. For numerically simple conversions, such as 60 fps to 30 fps: We recommend that you keep the default value, Drop duplicate. For numerically complex conversions, to avoid stutter: Choose Interpolate. This results in a smooth picture, but might introduce undesirable video artifacts. For complex frame rate conversions, especially if your source video has already been converted from its original cadence: Choose FrameFormer to do motion-compensated interpolation. FrameFormer uses the best conv
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FramerateConversionAlgorithm")]
    public FramerateConversionAlgorithm? FramerateConversionAlgorithm { get; init; }

    /// <summary>
    /// When you use the API for transcode jobs that use frame rate conversion, specify the frame rate as a fraction. For example, 24000 / 1001 = 23.976 fps. Use FramerateDenominator to specify the denominator of this fraction. In this example, use 1001 for the value of FramerateDenominator. When you use the console for transcode jobs that use frame rate conversion, provide the value as a decimal number for Framerate. In this example, specify 23.976.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FramerateDenominator")]
    public int? FramerateDenominator { get; init; }

    /// <summary>
    /// When you use the API for transcode jobs that use frame rate conversion, specify the frame rate as a fraction. For example, 24000 / 1001 = 23.976 fps. Use FramerateNumerator to specify the numerator of this fraction. In this example, use 24000 for the value of FramerateNumerator. When you use the console for transcode jobs that use frame rate conversion, provide the value as a decimal number for Framerate. In this example, specify 23.976.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FramerateNumerator")]
    public int? FramerateNumerator { get; init; }

    /// <summary>
    /// Specify whether to allow B-frames to be referenced by other frame types. To use reference B-frames when your GOP structure has 1 or more B-frames: Leave blank or keep the default value Enabled. We recommend that you choose Enabled to help improve the video quality of your output relative to its bitrate. To not use reference B-frames: Choose Disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GopBReference")]
    public GopBReference? GopBReference { get; init; }

    /// <summary>
    /// Specify the relative frequency of open to closed GOPs in this output. For example, if you want to allow four open GOPs and then require a closed GOP, set this value to 5. We recommend that you have the transcoder automatically choose this value for you based on characteristics of your input video. In the console, do this by keeping the default empty value. If you do explicitly specify a value, for segmented outputs, don't set this value to 0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GopClosedCadence")]
    public int? GopClosedCadence { get; init; }

    /// <summary>
    /// Use this setting only when you set GOP mode control to Specified, frames or Specified, seconds. Specify the GOP length using a whole number of frames or a decimal value of seconds. MediaConvert will interpret this value as frames or seconds depending on the value you choose for GOP mode control. If you want to allow MediaConvert to automatically determine GOP size, leave GOP size blank and set GOP mode control to Auto. If your output group specifies HLS, DASH, or CMAF, leave GOP size blank and set GOP mode control to Auto in each output in your output group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GopSize")]
    public double? GopSize { get; init; }

    /// <summary>
    /// Specify how the transcoder determines GOP size for this output. We recommend that you have the transcoder automatically choose this value for you based on characteristics of your input video. To enable this automatic behavior, choose Auto and and leave GOP size blank. By default, if you don't specify GOP mode control, MediaConvert will use automatic behavior. If your output group specifies HLS, DASH, or CMAF, set GOP mode control to Auto and leave GOP size blank in each output in your output group. To explicitly specify the GOP length, choose Specified, frames or Specified, seconds and then pr
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GopSizeUnits")]
    public GopSizeUnits? GopSizeUnits { get; init; }

    /// <summary>
    /// If your downstream systems have strict buffer requirements: Specify the minimum percentage of the HRD buffer that's available at the end of each encoded video segment. For the best video quality: Set to 0 or leave blank to automatically determine the final buffer fill percentage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HrdBufferFinalFillPercentage")]
    public int? HrdBufferFinalFillPercentage { get; init; }

    /// <summary>
    /// Percentage of the buffer that should initially be filled (HRD buffer model).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HrdBufferInitialFillPercentage")]
    public int? HrdBufferInitialFillPercentage { get; init; }

    /// <summary>
    /// Size of buffer (HRD buffer model) in bits. For example, enter five megabits as 5000000.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HrdBufferSize")]
    public int? HrdBufferSize { get; init; }

    /// <summary>
    /// Choose the scan line type for the output. Keep the default value, Progressive to create a progressive output, regardless of the scan type of your input. Use Top field first or Bottom field first to create an output that's interlaced with the same field polarity throughout. Use Follow, default top or Follow, default bottom to produce outputs with the same field polarity as the source. For jobs that have multiple inputs, the output field polarity might change over the course of the output. Follow behavior depends on the input scan type. If the source is interlaced, the output will be interlaced
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InterlaceMode")]
    public InterlaceMode? InterlaceMode { get; init; }

    /// <summary>
    /// Maximum bitrate in bits/second. For example, enter five megabits per second as 5000000. Required when Rate control mode is QVBR.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxBitrate")]
    public int? MaxBitrate { get; init; }

    /// <summary>
    /// Specify the minimum number of frames allowed between two IDR-frames in your output. This includes frames created at the start of a GOP or a scene change. Use Min I-Interval to improve video compression by varying GOP size when two IDR-frames would be created near each other. For example, if a regular cadence-driven IDR-frame would fall within 5 frames of a scene-change IDR-frame, and you set Min I-interval to 5, then the encoder would only write an IDR-frame for the scene-change. In this way, one GOP is shortened or extended. If a cadence-driven IDR-frame would be further than 5 frames from a
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinIInterval")]
    public int? MinIInterval { get; init; }

    /// <summary>
    /// Specify the number of B-frames between reference frames in this output. For the best video quality: Leave blank. MediaConvert automatically determines the number of B-frames to use based on the characteristics of your input video. To manually specify the number of B-frames between reference frames: Enter an integer from 0 to 7.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberBFramesBetweenReferenceFrames")]
    public int? NumberBFramesBetweenReferenceFrames { get; init; }

    /// <summary>
    /// Number of reference frames to use. The encoder may use more than requested if using B-frames and/or interlaced encoding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberReferenceFrames")]
    public int? NumberReferenceFrames { get; init; }

    /// <summary>
    /// Optional. Specify how the service determines the pixel aspect ratio (PAR) for this output. The default behavior, Follow source, uses the PAR from your input video for your output. To specify a different PAR in the console, choose any value other than Follow source. When you choose SPECIFIED for this setting, you must also specify values for the parNumerator and parDenominator settings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParControl")]
    public ParControl? ParControl { get; init; }

    /// <summary>
    /// Required when you set Pixel aspect ratio to SPECIFIED. On the console, this corresponds to any value other than Follow source. When you specify an output pixel aspect ratio (PAR) that is different from your input video PAR, provide your output PAR as a ratio. For example, for D1/DV NTSC widescreen, you would specify the ratio 40:33. In this example, the value for parDenominator is 33.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParDenominator")]
    public int? ParDenominator { get; init; }

    /// <summary>
    /// Required when you set Pixel aspect ratio to SPECIFIED. On the console, this corresponds to any value other than Follow source. When you specify an output pixel aspect ratio (PAR) that is different from your input video PAR, provide your output PAR as a ratio. For example, for D1/DV NTSC widescreen, you would specify the ratio 40:33. In this example, the value for parNumerator is 40.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParNumerator")]
    public int? ParNumerator { get; init; }

    /// <summary>
    /// Optionally choose one or more per frame metric reports to generate along with your output. You can use these metrics to analyze your video output according to one or more commonly used image quality metrics. You can specify per frame metrics for output groups or for individual outputs. When you do, MediaConvert writes a CSV (Comma-Separated Values) file to your S3 output destination, named after the output name and metric type. For example: videofile_PSNR.csv Jobs that generate per frame metrics will take longer to complete, depending on the resolution and complexity of your output. For exampl
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PerFrameMetrics")]
    public IReadOnlyList<PerFrameMetric>? PerFrameMetrics { get; init; }

    /// <summary>
    /// The Quality tuning level you choose represents a trade-off between the encoding speed of your job and the output video quality. For the fastest encoding speed at the cost of video quality: Choose Single pass. For a good balance between encoding speed and video quality: Leave blank or keep the default value Single pass HQ. For the best video quality, at the cost of encoding speed: Choose Multi pass HQ. MediaConvert performs an analysis pass on your input followed by an encoding pass. Outputs that use this feature incur pro-tier pricing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QualityTuningLevel")]
    public QualityTuningLevelH264Settings? QualityTuningLevel { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QvbrSettings")]
    public H264QvbrSettings? QvbrSettings { get; init; }

    /// <summary>
    /// Use this setting to specify whether this output has a variable bitrate (VBR), constant bitrate (CBR) or quality-defined variable bitrate (QVBR).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RateControlMode")]
    public RateControlModeQvbr? RateControlMode { get; init; }

    /// <summary>
    /// Places a PPS header on each encoded picture, even if repeated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RepeatPps")]
    public RepeatPps? RepeatPps { get; init; }

    /// <summary>
    /// Specify whether to apply Saliency aware encoding to your output. Use to improve the perceptual video quality of your output by allocating more encoding bits to the prominent or noticeable parts of your content. To apply saliency aware encoding, when possible: We recommend that you choose Preferred. The effects of Saliency aware encoding are best seen in lower bitrate outputs. When you choose Preferred, note that Saliency aware encoding will only apply to outputs that are 720p or higher in resolution. To not apply saliency aware encoding, prioritizing encoding speed over perceptual video qualit
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SaliencyAwareEncoding")]
    public SaliencyAwareEncoding? SaliencyAwareEncoding { get; init; }

    /// <summary>
    /// Use this setting for interlaced outputs, when your output frame rate is half of your input frame rate. In this situation, choose Optimized interlacing to create a better quality interlaced output. In this case, each progressive frame from the input corresponds to an interlaced field in the output. Keep the default value, Basic interlacing, for all other output frame rates. With basic interlacing, MediaConvert performs any frame rate conversion first and then interlaces the frames. When you choose Optimized interlacing and you set your output frame rate to a value that isn't suitable for optimi
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScanTypeConversionMode")]
    public ScanTypeConversionMode? ScanTypeConversionMode { get; init; }

    /// <summary>
    /// Enable this setting to insert I-frames at scene changes that the service automatically detects. This improves video quality and is enabled by default. If this output uses QVBR, choose Transition detection for further video quality improvement. For more information about QVBR, see https://docs.aws.amazon.com/console/mediaconvert/cbr-vbr-qvbr.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SceneChangeDetect")]
    public SceneChangeDetectVariantLdgkdk? SceneChangeDetect { get; init; }

    /// <summary>
    /// Number of slices per picture. Must be less than or equal to the number of macroblock rows for progressive pictures, and less than or equal to half the number of macroblock rows for interlaced pictures.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Slices")]
    public int? Slices { get; init; }

    /// <summary>
    /// Optional. Specify the duration, in milliseconds, of the sliding window over which MediaConvert enforces your Peak bitrate. When you specify a Peak bitrate but omit this value, MediaConvert uses a default sliding window of 1000.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SlidingWindowMs")]
    public int? SlidingWindowMs { get; init; }

    /// <summary>
    /// Optional. Specify an instantaneous peak bitrate ceiling, in bits/second, that MediaConvert enforces over the sliding window set by Peak bitrate window. For example, enter fifty megabits per second as 50000000. Applies in the VBR, CBR, and QVBR rate control modes. When you specify a value below Max bitrate, MediaConvert raises it to Max bitrate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SlidingWindowPeakBitrate")]
    public int? SlidingWindowPeakBitrate { get; init; }

    /// <summary>
    /// Ignore this setting unless your input frame rate is 23.976 or 24 frames per second (fps). Enable slow PAL to create a 25 fps output. When you enable slow PAL, MediaConvert relabels the video frames to 25 fps and resamples your audio to keep it synchronized with the video. Note that enabling this setting will slightly reduce the duration of your video. Required settings: You must also set Framerate to 25.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SlowPal")]
    public SlowPal? SlowPal { get; init; }

    /// <summary>
    /// Ignore this setting unless you need to comply with a specification that requires a specific value. If you don't have a specification requirement, we recommend that you adjust the softness of your output by using a lower value for the setting Sharpness or by enabling a noise reducer filter. The Softness setting specifies the quantization matrices that the encoder uses. Keep the default value, 0, for flat quantization. Choose the value 1 or 16 to use the default JVT softening quantization matricies from the H.264 specification. Choose a value from 17 to 128 to use planar interpolation. Increasin
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Softness")]
    public int? Softness { get; init; }

    /// <summary>
    /// Only use this setting when you change the default value, Auto, for the setting H264AdaptiveQuantization. When you keep all defaults, excluding H264AdaptiveQuantization and all other adaptive quantization from your JSON job specification, MediaConvert automatically applies the best types of quantization for your video content. When you set H264AdaptiveQuantization to a value other than AUTO, the default value for H264SpatialAdaptiveQuantization is Enabled. Keep this default value to adjust quantization within each frame based on spatial variation of content complexity. When you enable this feat
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpatialAdaptiveQuantization")]
    public SpatialAdaptiveQuantizationH264Settings? SpatialAdaptiveQuantization { get; init; }

    /// <summary>
    /// Produces a bitstream compliant with SMPTE RP-2027.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Syntax")]
    public Syntax? Syntax { get; init; }

    /// <summary>
    /// When you do frame rate conversion from 23.976 frames per second (fps) to 29.97 fps, and your output scan type is interlaced, you can optionally enable hard or soft telecine to create a smoother picture. Hard telecine produces a 29.97i output. Soft telecine produces an output with a 23.976 output that signals to the video player device to do the conversion during play back. When you keep the default value, None, MediaConvert does a standard frame rate conversion to 29.97 without doing anything with the field polarity to create a smoother picture.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Telecine")]
    public TelecineSoft? Telecine { get; init; }

    /// <summary>
    /// Only use this setting when you change the default value, AUTO, for the setting H264AdaptiveQuantization. When you keep all defaults, excluding H264AdaptiveQuantization and all other adaptive quantization from your JSON job specification, MediaConvert automatically applies the best types of quantization for your video content. When you set H264AdaptiveQuantization to a value other than AUTO, the default value for H264TemporalAdaptiveQuantization is Enabled. Keep this default value to adjust quantization within each frame based on temporal variation of content complexity. When you enable this fe
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TemporalAdaptiveQuantization")]
    public TemporalAdaptiveQuantization? TemporalAdaptiveQuantization { get; init; }

    /// <summary>
    /// Inserts timecode for each frame as 4 bytes of an unregistered SEI message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnregisteredSeiTimecode")]
    public UnregisteredSeiTimecode? UnregisteredSeiTimecode { get; init; }

    /// <summary>
    /// Specify how SPS and PPS NAL units are written in your output MP4 container, according to ISO/IEC 14496-15. If the location of these parameters doesn't matter in your workflow: Keep the default value, AVC1. MediaConvert writes SPS and PPS NAL units in the sample description ('stsd') box (but not into samples directly). To write SPS and PPS NAL units directly into samples (but not in the 'stsd' box): Choose AVC3. When you do, note that your output might not play properly with some downstream systems or players.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WriteMp4PackagingType")]
    public WriteMp4PackagingType? WriteMp4PackagingType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(H264Settings? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AdaptiveQuantization.ValueEquals(other.AdaptiveQuantization)
            && BandwidthReductionFilter.ValueEquals(other.BandwidthReductionFilter)
            && Bitrate.ValueEquals(other.Bitrate)
            && CodecLevel.ValueEquals(other.CodecLevel)
            && CodecProfile.ValueEquals(other.CodecProfile)
            && DynamicSubGop.ValueEquals(other.DynamicSubGop)
            && EndOfStreamMarkers.ValueEquals(other.EndOfStreamMarkers)
            && EntropyEncoding.ValueEquals(other.EntropyEncoding)
            && ExplicitWeightedPrediction.ValueEquals(other.ExplicitWeightedPrediction)
            && FieldEncoding.ValueEquals(other.FieldEncoding)
            && FlickerAdaptiveQuantization.ValueEquals(other.FlickerAdaptiveQuantization)
            && FramerateControl.ValueEquals(other.FramerateControl)
            && FramerateConversionAlgorithm.ValueEquals(other.FramerateConversionAlgorithm)
            && FramerateDenominator.ValueEquals(other.FramerateDenominator)
            && FramerateNumerator.ValueEquals(other.FramerateNumerator)
            && GopBReference.ValueEquals(other.GopBReference)
            && GopClosedCadence.ValueEquals(other.GopClosedCadence)
            && GopSize.ValueEquals(other.GopSize)
            && GopSizeUnits.ValueEquals(other.GopSizeUnits)
            && HrdBufferFinalFillPercentage.ValueEquals(other.HrdBufferFinalFillPercentage)
            && HrdBufferInitialFillPercentage.ValueEquals(other.HrdBufferInitialFillPercentage)
            && HrdBufferSize.ValueEquals(other.HrdBufferSize)
            && InterlaceMode.ValueEquals(other.InterlaceMode)
            && MaxBitrate.ValueEquals(other.MaxBitrate)
            && MinIInterval.ValueEquals(other.MinIInterval)
            && NumberBFramesBetweenReferenceFrames.ValueEquals(other.NumberBFramesBetweenReferenceFrames)
            && NumberReferenceFrames.ValueEquals(other.NumberReferenceFrames)
            && ParControl.ValueEquals(other.ParControl)
            && ParDenominator.ValueEquals(other.ParDenominator)
            && ParNumerator.ValueEquals(other.ParNumerator)
            && PerFrameMetrics.ValueEquals(other.PerFrameMetrics)
            && QualityTuningLevel.ValueEquals(other.QualityTuningLevel)
            && QvbrSettings.ValueEquals(other.QvbrSettings)
            && RateControlMode.ValueEquals(other.RateControlMode)
            && RepeatPps.ValueEquals(other.RepeatPps)
            && SaliencyAwareEncoding.ValueEquals(other.SaliencyAwareEncoding)
            && ScanTypeConversionMode.ValueEquals(other.ScanTypeConversionMode)
            && SceneChangeDetect.ValueEquals(other.SceneChangeDetect)
            && Slices.ValueEquals(other.Slices)
            && SlidingWindowMs.ValueEquals(other.SlidingWindowMs)
            && SlidingWindowPeakBitrate.ValueEquals(other.SlidingWindowPeakBitrate)
            && SlowPal.ValueEquals(other.SlowPal)
            && Softness.ValueEquals(other.Softness)
            && SpatialAdaptiveQuantization.ValueEquals(other.SpatialAdaptiveQuantization)
            && Syntax.ValueEquals(other.Syntax)
            && Telecine.ValueEquals(other.Telecine)
            && TemporalAdaptiveQuantization.ValueEquals(other.TemporalAdaptiveQuantization)
            && UnregisteredSeiTimecode.ValueEquals(other.UnregisteredSeiTimecode)
            && WriteMp4PackagingType.ValueEquals(other.WriteMp4PackagingType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AdaptiveQuantization);
        hash.AddValue(BandwidthReductionFilter);
        hash.AddValue(Bitrate);
        hash.AddValue(CodecLevel);
        hash.AddValue(CodecProfile);
        hash.AddValue(DynamicSubGop);
        hash.AddValue(EndOfStreamMarkers);
        hash.AddValue(EntropyEncoding);
        hash.AddValue(ExplicitWeightedPrediction);
        hash.AddValue(FieldEncoding);
        hash.AddValue(FlickerAdaptiveQuantization);
        hash.AddValue(FramerateControl);
        hash.AddValue(FramerateConversionAlgorithm);
        hash.AddValue(FramerateDenominator);
        hash.AddValue(FramerateNumerator);
        hash.AddValue(GopBReference);
        hash.AddValue(GopClosedCadence);
        hash.AddValue(GopSize);
        hash.AddValue(GopSizeUnits);
        hash.AddValue(HrdBufferFinalFillPercentage);
        hash.AddValue(HrdBufferInitialFillPercentage);
        hash.AddValue(HrdBufferSize);
        hash.AddValue(InterlaceMode);
        hash.AddValue(MaxBitrate);
        hash.AddValue(MinIInterval);
        hash.AddValue(NumberBFramesBetweenReferenceFrames);
        hash.AddValue(NumberReferenceFrames);
        hash.AddValue(ParControl);
        hash.AddValue(ParDenominator);
        hash.AddValue(ParNumerator);
        hash.AddValue(PerFrameMetrics);
        hash.AddValue(QualityTuningLevel);
        hash.AddValue(QvbrSettings);
        hash.AddValue(RateControlMode);
        hash.AddValue(RepeatPps);
        hash.AddValue(SaliencyAwareEncoding);
        hash.AddValue(ScanTypeConversionMode);
        hash.AddValue(SceneChangeDetect);
        hash.AddValue(Slices);
        hash.AddValue(SlidingWindowMs);
        hash.AddValue(SlidingWindowPeakBitrate);
        hash.AddValue(SlowPal);
        hash.AddValue(Softness);
        hash.AddValue(SpatialAdaptiveQuantization);
        hash.AddValue(Syntax);
        hash.AddValue(Telecine);
        hash.AddValue(TemporalAdaptiveQuantization);
        hash.AddValue(UnregisteredSeiTimecode);
        hash.AddValue(WriteMp4PackagingType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
