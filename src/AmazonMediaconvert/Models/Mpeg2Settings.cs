using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Models;

public record Mpeg2Settings
{
    /// <summary>
    /// Specify the strength of any adaptive quantization filters that you enable. The value that you choose here applies to the following settings: Spatial adaptive quantization, and Temporal adaptive quantization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdaptiveQuantization")]
    public AdaptiveQuantizationMpeg2Settings? AdaptiveQuantization { get; init; }

    /// <summary>
    /// Specify the average bitrate in bits per second. Required for VBR and CBR. For MS Smooth outputs, bitrates must be unique when rounded down to the nearest multiple of 1000.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Bitrate")]
    public int? Bitrate { get; init; }

    /// <summary>
    /// Use Level to set the MPEG-2 level for the video output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CodecLevel")]
    public CodecLevelMpeg2Settings? CodecLevel { get; init; }

    /// <summary>
    /// Use Profile to set the MPEG-2 profile for the video output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CodecProfile")]
    public CodecProfileMpeg2Settings? CodecProfile { get; init; }

    /// <summary>
    /// Choose Adaptive to improve subjective video quality for high-motion content. This will cause the service to use fewer B-frames (which infer information based on other frames) for high-motion portions of the video and more B-frames for low-motion portions. The maximum number of B-frames is limited by the value you provide for the setting B frames between reference frames.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DynamicSubGop")]
    public DynamicSubGopMpeg2Settings? DynamicSubGop { get; init; }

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
    /// Specify the relative frequency of open to closed GOPs in this output. For example, if you want to allow four open GOPs and then require a closed GOP, set this value to 5. When you create a streaming output, we recommend that you keep the default value, 1, so that players starting mid-stream receive an IDR frame as quickly as possible. Don't set this value to 0; that would break output segmenting.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GopClosedCadence")]
    public int? GopClosedCadence { get; init; }

    /// <summary>
    /// Specify the interval between keyframes, in seconds or frames, for this output. Default: 12 Related settings: When you specify the GOP size in seconds, set GOP mode control to Specified, seconds. The default value for GOP mode control is Frames.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GopSize")]
    public double? GopSize { get; init; }

    /// <summary>
    /// Specify the units for GOP size. If you don't specify a value here, by default the encoder measures GOP size in frames.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GopSizeUnits")]
    public GopSizeUnitsMpeg2Settings? GopSizeUnits { get; init; }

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
    /// Use Intra DC precision to set quantization precision for intra-block DC coefficients. If you choose the value auto, the service will automatically select the precision based on the per-frame compression ratio.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IntraDcPrecision")]
    public IntraDcPrecision? IntraDcPrecision { get; init; }

    /// <summary>
    /// Maximum bitrate in bits/second. For example, enter five megabits per second as 5000000.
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
    /// Specify the number of B-frames that MediaConvert puts between reference frames in this output. Valid values are whole numbers from 0 through 7. When you don't specify a value, MediaConvert defaults to 2.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberBFramesBetweenReferenceFrames")]
    public int? NumberBFramesBetweenReferenceFrames { get; init; }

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
    /// Optional. Use Quality tuning level to choose how you want to trade off encoding speed for output video quality. The default behavior is faster, lower quality, single-pass encoding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QualityTuningLevel")]
    public QualityTuningLevelMpeg2Settings? QualityTuningLevel { get; init; }

    /// <summary>
    /// Use Rate control mode to specify whether the bitrate is variable (vbr) or constant (cbr).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RateControlMode")]
    public RateControlModeMpeg2Settings? RateControlMode { get; init; }

    /// <summary>
    /// Use this setting for interlaced outputs, when your output frame rate is half of your input frame rate. In this situation, choose Optimized interlacing to create a better quality interlaced output. In this case, each progressive frame from the input corresponds to an interlaced field in the output. Keep the default value, Basic interlacing, for all other output frame rates. With basic interlacing, MediaConvert performs any frame rate conversion first and then interlaces the frames. When you choose Optimized interlacing and you set your output frame rate to a value that isn't suitable for optimi
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScanTypeConversionMode")]
    public ScanTypeConversionMode? ScanTypeConversionMode { get; init; }

    /// <summary>
    /// Enable this setting to insert I-frames at scene changes that the service automatically detects. This improves video quality and is enabled by default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SceneChangeDetect")]
    public SceneChangeDetectMpeg2Settings? SceneChangeDetect { get; init; }

    /// <summary>
    /// Optional. Specify the duration, in milliseconds, of the sliding window over which MediaConvert enforces your Peak bitrate. When you specify a Peak bitrate but omit this value, MediaConvert uses a default sliding window of 1000.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SlidingWindowMs")]
    public int? SlidingWindowMs { get; init; }

    /// <summary>
    /// Optional. Specify an instantaneous peak bitrate ceiling, in bits/second, that MediaConvert enforces over the sliding window set by Peak bitrate window. For example, enter fifty megabits per second as 50000000. Applies in the VBR and CBR rate control modes. When you specify a value below Max bitrate, MediaConvert raises it to Max bitrate.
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
    /// Ignore this setting unless you need to comply with a specification that requires a specific value. If you don't have a specification requirement, we recommend that you adjust the softness of your output by using a lower value for the setting Sharpness or by enabling a noise reducer filter. The Softness setting specifies the quantization matrices that the encoder uses. Keep the default value, 0, to use the AWS Elemental default matrices. Choose a value from 17 to 128 to use planar interpolation. Increasing values from 17 to 128 result in increasing reduction of high-frequency data. The value 12
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Softness")]
    public int? Softness { get; init; }

    /// <summary>
    /// Keep the default value, Enabled, to adjust quantization within each frame based on spatial variation of content complexity. When you enable this feature, the encoder uses fewer bits on areas that can sustain more distortion with no noticeable visual degradation and uses more bits on areas where any small distortion will be noticeable. For example, complex textured blocks are encoded with fewer bits and smooth textured blocks are encoded with more bits. Enabling this feature will almost always improve your video quality. Note, though, that this feature doesn't take into account where the viewer
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpatialAdaptiveQuantization")]
    public SpatialAdaptiveQuantization? SpatialAdaptiveQuantization { get; init; }

    /// <summary>
    /// Specify whether this output's video uses the D10 syntax. Keep the default value to not use the syntax. Related settings: When you choose D10 for your MXF profile, you must also set this value to D10.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Syntax")]
    public SyntaxMpeg2Settings? Syntax { get; init; }

    /// <summary>
    /// When you do frame rate conversion from 23.976 frames per second (fps) to 29.97 fps, and your output scan type is interlaced, you can optionally enable hard or soft telecine to create a smoother picture. Hard telecine produces a 29.97i output. Soft telecine produces an output with a 23.976 output that signals to the video player device to do the conversion during play back. When you keep the default value, None, MediaConvert does a standard frame rate conversion to 29.97 without doing anything with the field polarity to create a smoother picture.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Telecine")]
    public TelecineSoft? Telecine { get; init; }

    /// <summary>
    /// Keep the default value, Enabled, to adjust quantization within each frame based on temporal variation of content complexity. When you enable this feature, the encoder uses fewer bits on areas of the frame that aren't moving and uses more bits on complex objects with sharp edges that move a lot. For example, this feature improves the readability of text tickers on newscasts and scoreboards on sports matches. Enabling this feature will almost always improve your video quality. Note, though, that this feature doesn't take into account where the viewer's attention is likely to be. If viewers are l
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TemporalAdaptiveQuantization")]
    public TemporalAdaptiveQuantizationVariantUrydpd? TemporalAdaptiveQuantization { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Mpeg2Settings? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AdaptiveQuantization.ValueEquals(other.AdaptiveQuantization)
            && Bitrate.ValueEquals(other.Bitrate)
            && CodecLevel.ValueEquals(other.CodecLevel)
            && CodecProfile.ValueEquals(other.CodecProfile)
            && DynamicSubGop.ValueEquals(other.DynamicSubGop)
            && FramerateControl.ValueEquals(other.FramerateControl)
            && FramerateConversionAlgorithm.ValueEquals(other.FramerateConversionAlgorithm)
            && FramerateDenominator.ValueEquals(other.FramerateDenominator)
            && FramerateNumerator.ValueEquals(other.FramerateNumerator)
            && GopClosedCadence.ValueEquals(other.GopClosedCadence)
            && GopSize.ValueEquals(other.GopSize)
            && GopSizeUnits.ValueEquals(other.GopSizeUnits)
            && HrdBufferFinalFillPercentage.ValueEquals(other.HrdBufferFinalFillPercentage)
            && HrdBufferInitialFillPercentage.ValueEquals(other.HrdBufferInitialFillPercentage)
            && HrdBufferSize.ValueEquals(other.HrdBufferSize)
            && InterlaceMode.ValueEquals(other.InterlaceMode)
            && IntraDcPrecision.ValueEquals(other.IntraDcPrecision)
            && MaxBitrate.ValueEquals(other.MaxBitrate)
            && MinIInterval.ValueEquals(other.MinIInterval)
            && NumberBFramesBetweenReferenceFrames.ValueEquals(other.NumberBFramesBetweenReferenceFrames)
            && ParControl.ValueEquals(other.ParControl)
            && ParDenominator.ValueEquals(other.ParDenominator)
            && ParNumerator.ValueEquals(other.ParNumerator)
            && PerFrameMetrics.ValueEquals(other.PerFrameMetrics)
            && QualityTuningLevel.ValueEquals(other.QualityTuningLevel)
            && RateControlMode.ValueEquals(other.RateControlMode)
            && ScanTypeConversionMode.ValueEquals(other.ScanTypeConversionMode)
            && SceneChangeDetect.ValueEquals(other.SceneChangeDetect)
            && SlidingWindowMs.ValueEquals(other.SlidingWindowMs)
            && SlidingWindowPeakBitrate.ValueEquals(other.SlidingWindowPeakBitrate)
            && SlowPal.ValueEquals(other.SlowPal)
            && Softness.ValueEquals(other.Softness)
            && SpatialAdaptiveQuantization.ValueEquals(other.SpatialAdaptiveQuantization)
            && Syntax.ValueEquals(other.Syntax)
            && Telecine.ValueEquals(other.Telecine)
            && TemporalAdaptiveQuantization.ValueEquals(other.TemporalAdaptiveQuantization)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AdaptiveQuantization);
        hash.AddValue(Bitrate);
        hash.AddValue(CodecLevel);
        hash.AddValue(CodecProfile);
        hash.AddValue(DynamicSubGop);
        hash.AddValue(FramerateControl);
        hash.AddValue(FramerateConversionAlgorithm);
        hash.AddValue(FramerateDenominator);
        hash.AddValue(FramerateNumerator);
        hash.AddValue(GopClosedCadence);
        hash.AddValue(GopSize);
        hash.AddValue(GopSizeUnits);
        hash.AddValue(HrdBufferFinalFillPercentage);
        hash.AddValue(HrdBufferInitialFillPercentage);
        hash.AddValue(HrdBufferSize);
        hash.AddValue(InterlaceMode);
        hash.AddValue(IntraDcPrecision);
        hash.AddValue(MaxBitrate);
        hash.AddValue(MinIInterval);
        hash.AddValue(NumberBFramesBetweenReferenceFrames);
        hash.AddValue(ParControl);
        hash.AddValue(ParDenominator);
        hash.AddValue(ParNumerator);
        hash.AddValue(PerFrameMetrics);
        hash.AddValue(QualityTuningLevel);
        hash.AddValue(RateControlMode);
        hash.AddValue(ScanTypeConversionMode);
        hash.AddValue(SceneChangeDetect);
        hash.AddValue(SlidingWindowMs);
        hash.AddValue(SlidingWindowPeakBitrate);
        hash.AddValue(SlowPal);
        hash.AddValue(Softness);
        hash.AddValue(SpatialAdaptiveQuantization);
        hash.AddValue(Syntax);
        hash.AddValue(Telecine);
        hash.AddValue(TemporalAdaptiveQuantization);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
