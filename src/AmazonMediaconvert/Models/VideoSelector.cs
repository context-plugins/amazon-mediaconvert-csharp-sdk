using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Models;

public record VideoSelector
{
    /// <summary>
    /// Ignore this setting unless this input is a QuickTime animation with an alpha channel. Use this setting to create separate Key and Fill outputs. In each output, specify which part of the input MediaConvert uses. Leave this setting at the default value DISCARD to delete the alpha channel and preserve the video. Set it to REMAP_TO_LUMA to delete the video and map the alpha channel to the luma channel of your outputs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlphaBehavior")]
    public AlphaBehavior? AlphaBehavior { get; init; }

    /// <summary>
    /// If your input video has accurate color space metadata, or if you don't know about color space: Keep the default value, Follow. MediaConvert will automatically detect your input color space. If your input video has metadata indicating the wrong color space, or has missing metadata: Specify the accurate color space here. If your input video is HDR 10 and the SMPTE ST 2086 Mastering Display Color Volume static metadata isn't present in your video stream, or if that metadata is present but not accurate: Choose Force HDR 10. Specify correct values in the input HDR 10 metadata settings. For more inf
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ColorSpace")]
    public ColorSpace? ColorSpace { get; init; }

    /// <summary>
    /// There are two sources for color metadata, the input file and the job input settings Color space and HDR master display information settings. The Color space usage setting determines which takes precedence. Choose Force to use color metadata from the input job settings. If you don't specify values for those settings, the service defaults to using metadata from your input. FALLBACK - Choose Fallback to use color metadata from the source when it is present. If there's no color metadata in your input file, the service defaults to using values you specify in the input settings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ColorSpaceUsage")]
    public ColorSpaceUsage? ColorSpaceUsage { get; init; }

    /// <summary>
    /// Set Embedded timecode override to Use MDPM when your AVCHD input contains timecode tag data in the Modified Digital Video Pack Metadata. When you do, we recommend you also set Timecode source to Embedded. Leave Embedded timecode override blank, or set to None, when your input does not contain MDPM timecode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmbeddedTimecodeOverride")]
    public EmbeddedTimecodeOverride? EmbeddedTimecodeOverride { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Hdr10Metadata")]
    public Hdr10Metadata? Hdr10Metadata { get; init; }

    /// <summary>
    /// Specify the maximum mastering display luminance. Enter an integer from 0 to 2147483647, in units of 0.0001 nits. For example, enter 10000000 for 1000 nits.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxLuminance")]
    public int? MaxLuminance { get; init; }

    /// <summary>
    /// Use this setting if your input has video and audio durations that don't align, and your output or player has strict alignment requirements. Examples: Input audio track has a delayed start. Input video track ends before audio ends. When you set Pad video to Black, MediaConvert generates black video frames so that output video and audio durations match. Black video frames are added at the beginning or end, depending on your input. To keep the default behavior and not generate black video, set Pad video to Disabled or leave blank.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PadVideo")]
    public PadVideo? PadVideo { get; init; }

    /// <summary>
    /// Use PID to select specific video data from an input file. Specify this value as an integer; the system automatically converts it to the hexidecimal value. For example, 257 selects PID 0x101. A PID, or packet identifier, is an identifier for a set of data in an MPEG-2 transport stream container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Pid")]
    public int? Pid { get; init; }

    /// <summary>
    /// Selects a specific program from within a multi-program transport stream. Note that Quad 4K is not currently supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProgramNumber")]
    public int? ProgramNumber { get; init; }

    /// <summary>
    /// Use Rotate to specify how the service rotates your video. You can choose automatic rotation or specify a rotation. You can specify a clockwise rotation of 0, 90, 180, or 270 degrees. If your input video container is .mov or .mp4 and your input has rotation metadata, you can choose Automatic to have the service rotate your video according to the rotation specified in the metadata. The rotation must be within one degree of 90, 180, or 270 degrees. If the rotation metadata specifies any other rotation, the service will default to no rotation. By default, the service does no rotation, even if your
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rotate")]
    public Rotate? Rotate { get; init; }

    /// <summary>
    /// If the sample range metadata in your input video is accurate, or if you don't know about sample range, keep the default value, Follow, for this setting. When you do, the service automatically detects your input sample range. If your input video has metadata indicating the wrong sample range, specify the accurate sample range here. When you do, MediaConvert ignores any sample range information in the input metadata. Regardless of whether MediaConvert uses the input sample range or the sample range that you specify, MediaConvert uses the sample range for transcoding and also writes it to the out
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SampleRange")]
    public SampleRange? SampleRange { get; init; }

    /// <summary>
    /// Choose the video selector type for your HLS input. Use to specify which video rendition MediaConvert uses from your HLS input. To have MediaConvert automatically use the highest bitrate rendition from your HLS input: Keep the default value, Auto. To manually specify a rendition: Choose Stream. Then enter the unique stream number in the Streams array, starting at 1, corresponding to the stream order in the manifest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SelectorType")]
    public SelectorTypeVideoSelector? SelectorType { get; init; }

    /// <summary>
    /// Specify one or more video streams for MediaConvert to use from your HLS input. Enter an integer corresponding to the stream number, with the first stream in your HLS multivariant playlist starting at 1. For re-encoding workflows, MediaConvert uses the video stream that you select with the highest bitrate as the input. For video passthrough workflows, you specify whether to passthrough a single video stream or multiple video streams under Video selector source in the output video encoding settings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Streams")]
    public IReadOnlyList<int>? Streams { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VideoSelector? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AlphaBehavior.ValueEquals(other.AlphaBehavior)
            && ColorSpace.ValueEquals(other.ColorSpace)
            && ColorSpaceUsage.ValueEquals(other.ColorSpaceUsage)
            && EmbeddedTimecodeOverride.ValueEquals(other.EmbeddedTimecodeOverride)
            && Hdr10Metadata.ValueEquals(other.Hdr10Metadata)
            && MaxLuminance.ValueEquals(other.MaxLuminance)
            && PadVideo.ValueEquals(other.PadVideo)
            && Pid.ValueEquals(other.Pid)
            && ProgramNumber.ValueEquals(other.ProgramNumber)
            && Rotate.ValueEquals(other.Rotate)
            && SampleRange.ValueEquals(other.SampleRange)
            && SelectorType.ValueEquals(other.SelectorType)
            && Streams.ValueEquals(other.Streams)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AlphaBehavior);
        hash.AddValue(ColorSpace);
        hash.AddValue(ColorSpaceUsage);
        hash.AddValue(EmbeddedTimecodeOverride);
        hash.AddValue(Hdr10Metadata);
        hash.AddValue(MaxLuminance);
        hash.AddValue(PadVideo);
        hash.AddValue(Pid);
        hash.AddValue(ProgramNumber);
        hash.AddValue(Rotate);
        hash.AddValue(SampleRange);
        hash.AddValue(SelectorType);
        hash.AddValue(Streams);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
