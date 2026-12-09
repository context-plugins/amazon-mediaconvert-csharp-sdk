using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Models;

public record XavcSettings
{
    /// <summary>
    /// Keep the default value, Auto, for this setting to have MediaConvert automatically apply the best types of quantization for your video content. When you want to apply your quantization settings manually, you must set Adaptive quantization to a value other than Auto. Use this setting to specify the strength of any adaptive quantization filters that you enable. If you don't want MediaConvert to do any adaptive quantization in this transcode, set Adaptive quantization to Off. Related settings: The value that you choose here applies to the following settings: Flicker adaptive quantization (flickerA
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdaptiveQuantization")]
    public AdaptiveQuantizationXavcSettings? AdaptiveQuantization { get; init; }

    /// <summary>
    /// Optional. Choose a specific entropy encoding mode only when you want to override XAVC recommendations. If you choose the value auto, MediaConvert uses the mode that the XAVC file format specifies given this output's operating point.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EntropyEncoding")]
    public EntropyEncodingXavcSettings? EntropyEncoding { get; init; }

    /// <summary>
    /// If you are using the console, use the Frame rate setting to specify the frame rate for this output. If you want to keep the same frame rate as the input video, choose Follow source. If you want to do frame rate conversion, choose a frame rate from the dropdown list. The framerates shown in the dropdown list are decimal approximations of fractions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FramerateControl")]
    public FramerateControlXavcSettings? FramerateControl { get; init; }

    /// <summary>
    /// Choose the method that you want MediaConvert to use when increasing or decreasing your video's frame rate. For numerically simple conversions, such as 60 fps to 30 fps: We recommend that you keep the default value, Drop duplicate. For numerically complex conversions, to avoid stutter: Choose Interpolate. This results in a smooth picture, but might introduce undesirable video artifacts. For complex frame rate conversions, especially if your source video has already been converted from its original cadence: Choose FrameFormer to do motion-compensated interpolation. FrameFormer uses the best conv
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FramerateConversionAlgorithm")]
    public FramerateConversionAlgorithm? FramerateConversionAlgorithm { get; init; }

    /// <summary>
    /// When you use the API for transcode jobs that use frame rate conversion, specify the frame rate as a fraction. For example, 24000 / 1001 = 23.976 fps. Use FramerateDenominator to specify the denominator of this fraction. In this example, use 1001 for the value of FramerateDenominator. When you use the console for transcode jobs that use frame rate conversion, provide the value as a decimal number for Frame rate. In this example, specify 23.976.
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
    /// Optionally choose one or more per frame metric reports to generate along with your output. You can use these metrics to analyze your video output according to one or more commonly used image quality metrics. You can specify per frame metrics for output groups or for individual outputs. When you do, MediaConvert writes a CSV (Comma-Separated Values) file to your S3 output destination, named after the output name and metric type. For example: videofile_PSNR.csv Jobs that generate per frame metrics will take longer to complete, depending on the resolution and complexity of your output. For exampl
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PerFrameMetrics")]
    public IReadOnlyList<PerFrameMetric>? PerFrameMetrics { get; init; }

    /// <summary>
    /// Specify the XAVC profile for this output. For more information, see the Sony documentation at https://www.xavc-info.org/. Note that when you choose XAVC_HD_INTRA_CBG, MediaConvert supports interlaced outputs only when they are top field first and your output frame rate is 25 or 29.97 fps.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Profile")]
    public ProfileXavcSettings? Profile { get; init; }

    /// <summary>
    /// Ignore this setting unless your input frame rate is 23.976 or 24 frames per second (fps). Enable slow PAL to create a 25 fps output by relabeling the video frames and resampling your audio. Note that enabling this setting will slightly reduce the duration of your video. Related settings: You must also set Frame rate to 25.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SlowPal")]
    public SlowPalXavcSettings? SlowPal { get; init; }

    /// <summary>
    /// Ignore this setting unless your downstream workflow requires that you specify it explicitly. Otherwise, we recommend that you adjust the softness of your output by using a lower value for the setting Sharpness or by enabling a noise reducer filter. The Softness setting specifies the quantization matrices that the encoder uses. Keep the default value, 0, for flat quantization. Choose the value 1 or 16 to use the default JVT softening quantization matricies from the H.264 specification. Choose a value from 17 to 128 to use planar interpolation. Increasing values from 17 to 128 result in increasi
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Softness")]
    public int? Softness { get; init; }

    /// <summary>
    /// The best way to set up adaptive quantization is to keep the default value, Auto, for the setting Adaptive quantization. When you do so, MediaConvert automatically applies the best types of quantization for your video content. Include this setting in your JSON job specification only when you choose to change the default value for Adaptive quantization. For this setting, keep the default value, Enabled, to adjust quantization within each frame based on spatial variation of content complexity. When you enable this feature, the encoder uses fewer bits on areas that can sustain more distortion with
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpatialAdaptiveQuantization")]
    public SpatialAdaptiveQuantizationXavcSettings? SpatialAdaptiveQuantization { get; init; }

    /// <summary>
    /// The best way to set up adaptive quantization is to keep the default value, Auto, for the setting Adaptive quantization. When you do so, MediaConvert automatically applies the best types of quantization for your video content. Include this setting in your JSON job specification only when you choose to change the default value for Adaptive quantization. For this setting, keep the default value, Enabled, to adjust quantization within each frame based on temporal variation of content complexity. When you enable this feature, the encoder uses fewer bits on areas of the frame that aren't moving and
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TemporalAdaptiveQuantization")]
    public TemporalAdaptiveQuantizationXavcSettings? TemporalAdaptiveQuantization { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Xavc4kIntraCbgProfileSettings")]
    public Xavc4KIntraCbgProfileSettings? Xavc4KIntraCbgProfileSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Xavc4kIntraVbrProfileSettings")]
    public Xavc4KIntraVbrProfileSettings? Xavc4KIntraVbrProfileSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Xavc4kProfileSettings")]
    public Xavc4KProfileSettings? Xavc4KProfileSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("XavcHdIntraCbgProfileSettings")]
    public XavcHdIntraCbgProfileSettings? XavcHdIntraCbgProfileSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("XavcHdProfileSettings")]
    public XavcHdProfileSettings? XavcHdProfileSettings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(XavcSettings? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AdaptiveQuantization.ValueEquals(other.AdaptiveQuantization)
            && EntropyEncoding.ValueEquals(other.EntropyEncoding)
            && FramerateControl.ValueEquals(other.FramerateControl)
            && FramerateConversionAlgorithm.ValueEquals(other.FramerateConversionAlgorithm)
            && FramerateDenominator.ValueEquals(other.FramerateDenominator)
            && FramerateNumerator.ValueEquals(other.FramerateNumerator)
            && PerFrameMetrics.ValueEquals(other.PerFrameMetrics)
            && Profile.ValueEquals(other.Profile)
            && SlowPal.ValueEquals(other.SlowPal)
            && Softness.ValueEquals(other.Softness)
            && SpatialAdaptiveQuantization.ValueEquals(other.SpatialAdaptiveQuantization)
            && TemporalAdaptiveQuantization.ValueEquals(other.TemporalAdaptiveQuantization)
            && Xavc4KIntraCbgProfileSettings.ValueEquals(other.Xavc4KIntraCbgProfileSettings)
            && Xavc4KIntraVbrProfileSettings.ValueEquals(other.Xavc4KIntraVbrProfileSettings)
            && Xavc4KProfileSettings.ValueEquals(other.Xavc4KProfileSettings)
            && XavcHdIntraCbgProfileSettings.ValueEquals(other.XavcHdIntraCbgProfileSettings)
            && XavcHdProfileSettings.ValueEquals(other.XavcHdProfileSettings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AdaptiveQuantization);
        hash.AddValue(EntropyEncoding);
        hash.AddValue(FramerateControl);
        hash.AddValue(FramerateConversionAlgorithm);
        hash.AddValue(FramerateDenominator);
        hash.AddValue(FramerateNumerator);
        hash.AddValue(PerFrameMetrics);
        hash.AddValue(Profile);
        hash.AddValue(SlowPal);
        hash.AddValue(Softness);
        hash.AddValue(SpatialAdaptiveQuantization);
        hash.AddValue(TemporalAdaptiveQuantization);
        hash.AddValue(Xavc4KIntraCbgProfileSettings);
        hash.AddValue(Xavc4KIntraVbrProfileSettings);
        hash.AddValue(Xavc4KProfileSettings);
        hash.AddValue(XavcHdIntraCbgProfileSettings);
        hash.AddValue(XavcHdProfileSettings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
