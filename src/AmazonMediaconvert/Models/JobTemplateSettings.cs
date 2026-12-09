using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;

namespace AmazonMediaconvert.Models;

public record JobTemplateSettings
{
    /// <summary>
    /// When specified, this offset (in milliseconds) is added to the input Ad Avail PTS time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdAvailOffset")]
    public int? AdAvailOffset { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailBlanking")]
    public AvailBlanking? AvailBlanking { get; init; }

    /// <summary>
    /// Use 3D LUTs to specify custom color mapping behavior when you convert from one color space into another. You can include up to 8 different 3D LUTs. For more information, see: https://docs.aws.amazon.com/mediaconvert/latest/ug/3d-luts.html
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ColorConversion3DLUTSettings")]
    public IReadOnlyList<ColorConversion3DlutSetting>? ColorConversion3DlutSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Esam")]
    public EsamSettings? Esam { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtendedDataServices")]
    public ExtendedDataServices? ExtendedDataServices { get; init; }

    /// <summary>
    /// Specify the input that MediaConvert references for your default output settings. MediaConvert uses this input's Resolution, Frame rate, and Pixel aspect ratio for all outputs that you don't manually specify different output settings for. Enabling this setting will disable "Follow source" for all other inputs. If MediaConvert cannot follow your source, for example if you specify an audio-only input, MediaConvert uses the first followable input instead. In your JSON job specification, enter an integer from 1 to 150 corresponding to the order of your inputs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FollowSource")]
    public int? FollowSource { get; init; }

    /// <summary>
    /// Use Inputs to define the source file used in the transcode job. There can only be one input in a job template. Using the API, you can include multiple inputs when referencing a job template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Inputs")]
    public IReadOnlyList<InputTemplate>? Inputs { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KantarWatermark")]
    public KantarWatermarkSettings? KantarWatermark { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MotionImageInserter")]
    public MotionImageInserter? MotionImageInserter { get; init; }

    /// <summary>
    /// Array of motion image inserters for overlaying multiple independent motion graphics. Compositing order follows array index. Mutually exclusive with motionImageInserter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MotionImageInserters")]
    public IReadOnlyList<MotionImageInserter>? MotionImageInserters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NielsenConfiguration")]
    public NielsenConfiguration? NielsenConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NielsenNonLinearWatermark")]
    public NielsenNonLinearWatermarkSettings? NielsenNonLinearWatermark { get; init; }

    /// <summary>
    /// Contains one group of settings for each set of outputs that share a common package type. All unpackaged files (MPEG-4, MPEG-2 TS, Quicktime, MXF, and no container) are grouped in a single output group as well. Required in is a group of settings that apply to the whole group. This required object depends on the value you set for Type. Type, settings object pairs are as follows. * FILE_GROUP_SETTINGS, FileGroupSettings * HLS_GROUP_SETTINGS, HlsGroupSettings * DASH_ISO_GROUP_SETTINGS, DashIsoGroupSettings * MS_SMOOTH_GROUP_SETTINGS, MsSmoothGroupSettings * CMAF_GROUP_SETTINGS, CmafGroupSettings
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutputGroups")]
    public IReadOnlyList<OutputGroup>? OutputGroups { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimecodeConfig")]
    public TimecodeConfig? TimecodeConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimedMetadataInsertion")]
    public TimedMetadataInsertion? TimedMetadataInsertion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(JobTemplateSettings? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AdAvailOffset.ValueEquals(other.AdAvailOffset)
            && AvailBlanking.ValueEquals(other.AvailBlanking)
            && ColorConversion3DlutSettings.ValueEquals(other.ColorConversion3DlutSettings)
            && Esam.ValueEquals(other.Esam)
            && ExtendedDataServices.ValueEquals(other.ExtendedDataServices)
            && FollowSource.ValueEquals(other.FollowSource)
            && Inputs.ValueEquals(other.Inputs)
            && KantarWatermark.ValueEquals(other.KantarWatermark)
            && MotionImageInserter.ValueEquals(other.MotionImageInserter)
            && MotionImageInserters.ValueEquals(other.MotionImageInserters)
            && NielsenConfiguration.ValueEquals(other.NielsenConfiguration)
            && NielsenNonLinearWatermark.ValueEquals(other.NielsenNonLinearWatermark)
            && OutputGroups.ValueEquals(other.OutputGroups)
            && TimecodeConfig.ValueEquals(other.TimecodeConfig)
            && TimedMetadataInsertion.ValueEquals(other.TimedMetadataInsertion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AdAvailOffset);
        hash.AddValue(AvailBlanking);
        hash.AddValue(ColorConversion3DlutSettings);
        hash.AddValue(Esam);
        hash.AddValue(ExtendedDataServices);
        hash.AddValue(FollowSource);
        hash.AddValue(Inputs);
        hash.AddValue(KantarWatermark);
        hash.AddValue(MotionImageInserter);
        hash.AddValue(MotionImageInserters);
        hash.AddValue(NielsenConfiguration);
        hash.AddValue(NielsenNonLinearWatermark);
        hash.AddValue(OutputGroups);
        hash.AddValue(TimecodeConfig);
        hash.AddValue(TimedMetadataInsertion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
