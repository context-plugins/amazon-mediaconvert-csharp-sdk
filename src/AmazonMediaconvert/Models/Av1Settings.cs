using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Models;

public record Av1Settings
{
    /// <summary>
    /// Specify the strength of any adaptive quantization filters that you enable. The value that you choose here applies to Spatial adaptive quantization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdaptiveQuantization")]
    public AdaptiveQuantization? AdaptiveQuantization { get; init; }

    /// <summary>
    /// Specify the Bit depth. You can choose 8-bit or 10-bit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BitDepth")]
    public BitDepth? BitDepth { get; init; }

    /// <summary>
    /// Specify the average bitrate in bits per second. Required when Rate control mode is CBR.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Bitrate")]
    public int? Bitrate { get; init; }

    /// <summary>
    /// Film grain synthesis replaces film grain present in your content with similar quality synthesized AV1 film grain. We recommend that you choose Enabled to reduce the bandwidth of your QVBR quality level 5, 6, 7, or 8 outputs. For QVBR quality level 9 or 10 outputs we recommend that you keep the default value, Disabled. When you include Film grain synthesis, you cannot include the Noise reducer preprocessor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FilmGrainSynthesis")]
    public FilmGrainSynthesis? FilmGrainSynthesis { get; init; }

    /// <summary>
    /// Use the Framerate setting to specify the frame rate for this output. If you want to keep the same frame rate as the input video, choose Follow source. If you want to do frame rate conversion, choose a frame rate from the dropdown list or choose Custom. The framerates shown in the dropdown list are decimal approximations of fractions. If you choose Custom, specify your frame rate as a fraction.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FramerateControl")]
    public FramerateControl? FramerateControl { get; init; }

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
    /// Specify the GOP length (keyframe interval) in frames. With AV1, MediaConvert doesn't support GOP length in seconds. This value must be greater than zero and preferably equal to 1 + ((numberBFrames + 1) * x), where x is an integer value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GopSize")]
    public double? GopSize { get; init; }

    /// <summary>
    /// Maximum bitrate in bits/second. For example, enter five megabits per second as 5000000. Required when Rate control mode is QVBR.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxBitrate")]
    public int? MaxBitrate { get; init; }

    /// <summary>
    /// Specify from the number of B-frames, in the range of 0-15. For AV1 encoding, we recommend using 7 or 15. Choose a larger number for a lower bitrate and smaller file size; choose a smaller number for better video quality.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberBFramesBetweenReferenceFrames")]
    public int? NumberBFramesBetweenReferenceFrames { get; init; }

    /// <summary>
    /// Optionally choose one or more per frame metric reports to generate along with your output. You can use these metrics to analyze your video output according to one or more commonly used image quality metrics. You can specify per frame metrics for output groups or for individual outputs. When you do, MediaConvert writes a CSV (Comma-Separated Values) file to your S3 output destination, named after the output name and metric type. For example: videofile_PSNR.csv Jobs that generate per frame metrics will take longer to complete, depending on the resolution and complexity of your output. For exampl
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PerFrameMetrics")]
    public IReadOnlyList<PerFrameMetric>? PerFrameMetrics { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QvbrSettings")]
    public Av1QvbrSettings? QvbrSettings { get; init; }

    /// <summary>
    /// 'With AV1 outputs, for rate control mode, MediaConvert supports quality-defined variable bitrate (QVBR) and constant bitrate (CBR). You can''t use VBR.'
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RateControlMode")]
    public RateControlModeAv1Settings? RateControlMode { get; init; }

    /// <summary>
    /// Optional. Use this setting to have the service insert I-frames at scene changes that it automatically detects. For AV1, scene change detection is disabled by default. Choose Enabled to insert I-frames at detected scene changes, which can improve video quality. If this output uses QVBR, you can instead choose Transition detection for further video quality improvement. For more information about QVBR, see https://docs.aws.amazon.com/console/mediaconvert/cbr-vbr-qvbr.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SceneChangeDetect")]
    public SceneChangeDetect? SceneChangeDetect { get; init; }

    /// <summary>
    /// Specify the number of slices per picture. This value must be 1, 2, 4, 8, 16, or 32. For progressive pictures, this value must be less than or equal to the number of macroblock rows. For interlaced pictures, this value must be less than or equal to half the number of macroblock rows.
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
    /// Optional. Specify an instantaneous peak bitrate ceiling, in bits/second, that MediaConvert enforces over the sliding window set by Peak bitrate window. For example, enter fifty megabits per second as 50000000. Applies in the QVBR rate control mode. When you specify a value below Max bitrate, MediaConvert raises it to Max bitrate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SlidingWindowPeakBitrate")]
    public int? SlidingWindowPeakBitrate { get; init; }

    /// <summary>
    /// Keep the default value, Enabled, to adjust quantization within each frame based on spatial variation of content complexity. When you enable this feature, the encoder uses fewer bits on areas that can sustain more distortion with no noticeable visual degradation and uses more bits on areas where any small distortion will be noticeable. For example, complex textured blocks are encoded with fewer bits and smooth textured blocks are encoded with more bits. Enabling this feature will almost always improve your video quality. Note, though, that this feature doesn't take into account where the viewer
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpatialAdaptiveQuantization")]
    public SpatialAdaptiveQuantization? SpatialAdaptiveQuantization { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Av1Settings? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AdaptiveQuantization.ValueEquals(other.AdaptiveQuantization)
            && BitDepth.ValueEquals(other.BitDepth)
            && Bitrate.ValueEquals(other.Bitrate)
            && FilmGrainSynthesis.ValueEquals(other.FilmGrainSynthesis)
            && FramerateControl.ValueEquals(other.FramerateControl)
            && FramerateConversionAlgorithm.ValueEquals(other.FramerateConversionAlgorithm)
            && FramerateDenominator.ValueEquals(other.FramerateDenominator)
            && FramerateNumerator.ValueEquals(other.FramerateNumerator)
            && GopSize.ValueEquals(other.GopSize)
            && MaxBitrate.ValueEquals(other.MaxBitrate)
            && NumberBFramesBetweenReferenceFrames.ValueEquals(other.NumberBFramesBetweenReferenceFrames)
            && PerFrameMetrics.ValueEquals(other.PerFrameMetrics)
            && QvbrSettings.ValueEquals(other.QvbrSettings)
            && RateControlMode.ValueEquals(other.RateControlMode)
            && SceneChangeDetect.ValueEquals(other.SceneChangeDetect)
            && Slices.ValueEquals(other.Slices)
            && SlidingWindowMs.ValueEquals(other.SlidingWindowMs)
            && SlidingWindowPeakBitrate.ValueEquals(other.SlidingWindowPeakBitrate)
            && SpatialAdaptiveQuantization.ValueEquals(other.SpatialAdaptiveQuantization)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AdaptiveQuantization);
        hash.AddValue(BitDepth);
        hash.AddValue(Bitrate);
        hash.AddValue(FilmGrainSynthesis);
        hash.AddValue(FramerateControl);
        hash.AddValue(FramerateConversionAlgorithm);
        hash.AddValue(FramerateDenominator);
        hash.AddValue(FramerateNumerator);
        hash.AddValue(GopSize);
        hash.AddValue(MaxBitrate);
        hash.AddValue(NumberBFramesBetweenReferenceFrames);
        hash.AddValue(PerFrameMetrics);
        hash.AddValue(QvbrSettings);
        hash.AddValue(RateControlMode);
        hash.AddValue(SceneChangeDetect);
        hash.AddValue(Slices);
        hash.AddValue(SlidingWindowMs);
        hash.AddValue(SlidingWindowPeakBitrate);
        hash.AddValue(SpatialAdaptiveQuantization);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
