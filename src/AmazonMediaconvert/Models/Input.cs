using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Models;

public record Input
{
    /// <summary>
    /// Use to remove noise, blocking, blurriness, or ringing from your input as a pre-filter step before encoding. The Advanced input filter removes more types of compression artifacts and is an improvement when compared to basic Deblock and Denoise filters. To remove video compression artifacts from your input and improve the video quality: Choose Enabled. Additionally, this filter can help increase the video quality of your output relative to its bitrate, since noisy inputs are more complex and require more bits to encode. To help restore loss of detail after applying the filter, you can optionally
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdvancedInputFilter")]
    public AdvancedInputFilter? AdvancedInputFilter { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdvancedInputFilterSettings")]
    public AdvancedInputFilterSettings? AdvancedInputFilterSettings { get; init; }

    /// <summary>
    /// Use audio selector groups to combine multiple sidecar audio inputs so that you can assign them to a single output audio tab. Note that, if you're working with embedded audio, it's simpler to assign multiple input tracks into a single audio selector rather than use an audio selector group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AudioSelectorGroups")]
    public IReadOnlyDictionary<string, AudioSelectorGroup>? AudioSelectorGroups
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Use Audio selectors to specify a track or set of tracks from the input that you will use in your outputs. You can use multiple Audio selectors per input.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AudioSelectors")]
    public IReadOnlyDictionary<string, AudioSelector>? AudioSelectors
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Use captions selectors to specify the captions data from your input that you use in your outputs. You can use up to 100 captions selectors per input.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CaptionSelectors")]
    public IReadOnlyDictionary<string, CaptionSelector>? CaptionSelectors
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Crop")]
    public Rectangle? Crop { get; init; }

    /// <summary>
    /// Enable Deblock to produce smoother motion in the output. Default is disabled. Only manually controllable for MPEG2 and uncompressed video inputs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeblockFilter")]
    public DeblockFilter? DeblockFilter { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DecryptionSettings")]
    public InputDecryptionSettings? DecryptionSettings { get; init; }

    /// <summary>
    /// Enable Denoise to filter noise from the input. Default is disabled. Only applicable to MPEG2, H.264, H.265, and uncompressed video inputs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DenoiseFilter")]
    public DenoiseFilter? DenoiseFilter { get; init; }

    /// <summary>
    /// Use this setting only when your video source has Dolby Vision studio mastering metadata that is carried in a separate XML file. Specify the Amazon S3 location for the metadata XML file. MediaConvert uses this file to provide global and frame-level metadata for Dolby Vision preprocessing. When you specify a file here and your input also has interleaved global and frame level metadata, MediaConvert ignores the interleaved metadata and uses only the the metadata from this external XML file. Note that your IAM service role must grant MediaConvert read permissions to this file. For more information
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DolbyVisionMetadataXml")]
    public string? DolbyVisionMetadataXml { get; init; }

    /// <summary>
    /// Use Dynamic audio selectors when you do not know the track layout of your source when you submit your job, but want to select multiple audio tracks. When you include an audio track in your output and specify this Dynamic audio selector as the Audio source, MediaConvert creates an output audio track for each dynamically selected track. Note that when you include a Dynamic audio selector for two or more inputs, each input must have the same number of audio tracks and audio channels.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DynamicAudioSelectors")]
    public IReadOnlyDictionary<string, DynamicAudioSelector>? DynamicAudioSelectors
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Specify the source file for your transcoding job. You can use multiple inputs in a single job. The service concatenates these inputs, in the order that you specify them in the job, to create the outputs. For standard inputs, provide the path to your S3, HTTP, or HTTPS source file. For example, s3://amzn-s3-demo-bucket/input.mp4 for an Amazon S3 input or https://example.com/input.mp4 for an HTTPS input. For TAMS inputs, specify the HTTPS endpoint of your TAMS server. For example, https://tams-server.example.com . When you do, also specify Source ID, Timerange, GAP handling, and the Authorizatio
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FileInput")]
    public string? FileInput { get; init; }

    /// <summary>
    /// Specify whether to apply input filtering to improve the video quality of your input. To apply filtering depending on your input type and quality: Choose Auto. To apply no filtering: Choose Disable. To apply filtering regardless of your input type and quality: Choose Force. When you do, you must also specify a value for Filter strength.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FilterEnable")]
    public FilterEnable? FilterEnable { get; init; }

    /// <summary>
    /// Specify the strength of the input filter. To apply an automatic amount of filtering based the compression artifacts measured in your input: We recommend that you leave Filter strength blank and set Filter enable to Auto. To manually apply filtering: Enter a value from 1 to 5, where 1 is the least amount of filtering and 5 is the most. The value that you enter applies to the strength of the Deblock or Denoise filters, or to the strength of the Advanced input filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FilterStrength")]
    public int? FilterStrength { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageInserter")]
    public ImageInserter? ImageInserter { get; init; }

    /// <summary>
    /// Contains sets of start and end times that together specify a portion of the input to be used in the outputs. If you provide only a start time, the clip will be the entire input from that point to the end. If you provide only an end time, it will be the entire input up to that point. When you specify more than one input clip, the transcoding service creates the job outputs by stringing the clips together in the order you specify them.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InputClippings")]
    public IReadOnlyList<InputClipping>? InputClippings { get; init; }

    /// <summary>
    /// When you have a progressive segmented frame (PsF) input, use this setting to flag the input as PsF. MediaConvert doesn't automatically detect PsF. Therefore, flagging your input as PsF results in better preservation of video quality when you do deinterlacing and frame rate conversion. If you don't specify, the default value is Auto. Auto is the correct setting for all inputs that are not PsF. Don't set this value to PsF when your input is interlaced. Doing so creates horizontal interlacing artifacts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InputScanType")]
    public InputScanType? InputScanType { get; init; }

    /// <summary>
    /// Specify the enhancement layer input video file path for Multi View outputs. The base layer input is treated as the left eye and this Multi View input is treated as the right eye. Only one Multi View input is currently supported. MediaConvert encodes both views into a single MV-HEVC output codec. When you add MultiViewSettings to your job, you can only produce Multi View outputs. Adding any other codec output to the same job is not supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MultiViewSettings")]
    public IReadOnlyList<MultiViewSettings>? MultiViewSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Position")]
    public Rectangle? Position { get; init; }

    /// <summary>
    /// Use Program to select a specific program from within a multi-program transport stream. Note that Quad 4K is not currently supported. Default is the first program within the transport stream. If the program you specify doesn't exist, the transcoding service will use this default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProgramNumber")]
    public int? ProgramNumber { get; init; }

    /// <summary>
    /// Set PSI control for transport stream inputs to specify which data the demux process to scans. * Ignore PSI - Scan all PIDs for audio and video. * Use PSI - Scan only PSI data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PsiControl")]
    public PsiControl? PsiControl { get; init; }

    /// <summary>
    /// Provide a list of any necessary supplemental IMPs. You need supplemental IMPs if the CPL that you're using for your input is in an incomplete IMP. Specify either the supplemental IMP directories with a trailing slash or the ASSETMAP.xml files. For example ["s3://bucket/ov/", "s3://bucket/vf2/ASSETMAP.xml"]. You don't need to specify the IMP that contains your input CPL, because the service automatically detects it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupplementalImps")]
    public IReadOnlyList<string>? SupplementalImps { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TamsSettings")]
    public InputTamsSettings? TamsSettings { get; init; }

    /// <summary>
    /// Use this Timecode source setting, located under the input settings, to specify how the service counts input video frames. This input frame count affects only the behavior of features that apply to a single input at a time, such as input clipping and synchronizing some captions formats. Choose Embedded to use the timecodes in your input video. Choose Start at zero to start the first frame at zero. Choose Specified start to start the first frame at the timecode that you specify in the setting Start timecode. If you don't specify a value for Timecode source, the service will use Embedded by defau
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimecodeSource")]
    public TimecodeSource? TimecodeSource { get; init; }

    /// <summary>
    /// Specify the timecode that you want the service to use for this input's initial frame. To use this setting, you must set the Timecode source setting, located under the input settings, to Specified start. For more information about timecodes, see https://docs.aws.amazon.com/console/mediaconvert/timecode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimecodeStart")]
    public string? TimecodeStart { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VideoGenerator")]
    public InputVideoGenerator? VideoGenerator { get; init; }

    /// <summary>
    /// Contains an array of video overlays.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VideoOverlays")]
    public IReadOnlyList<VideoOverlay>? VideoOverlays { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VideoSelector")]
    public VideoSelector? VideoSelector { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Input? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AdvancedInputFilter.ValueEquals(other.AdvancedInputFilter)
            && AdvancedInputFilterSettings.ValueEquals(other.AdvancedInputFilterSettings)
            && AudioSelectorGroups.ValueEquals(other.AudioSelectorGroups)
            && AudioSelectors.ValueEquals(other.AudioSelectors)
            && CaptionSelectors.ValueEquals(other.CaptionSelectors)
            && Crop.ValueEquals(other.Crop)
            && DeblockFilter.ValueEquals(other.DeblockFilter)
            && DecryptionSettings.ValueEquals(other.DecryptionSettings)
            && DenoiseFilter.ValueEquals(other.DenoiseFilter)
            && DolbyVisionMetadataXml.ValueEquals(other.DolbyVisionMetadataXml)
            && DynamicAudioSelectors.ValueEquals(other.DynamicAudioSelectors)
            && FileInput.ValueEquals(other.FileInput)
            && FilterEnable.ValueEquals(other.FilterEnable)
            && FilterStrength.ValueEquals(other.FilterStrength)
            && ImageInserter.ValueEquals(other.ImageInserter)
            && InputClippings.ValueEquals(other.InputClippings)
            && InputScanType.ValueEquals(other.InputScanType)
            && MultiViewSettings.ValueEquals(other.MultiViewSettings)
            && Position.ValueEquals(other.Position)
            && ProgramNumber.ValueEquals(other.ProgramNumber)
            && PsiControl.ValueEquals(other.PsiControl)
            && SupplementalImps.ValueEquals(other.SupplementalImps)
            && TamsSettings.ValueEquals(other.TamsSettings)
            && TimecodeSource.ValueEquals(other.TimecodeSource)
            && TimecodeStart.ValueEquals(other.TimecodeStart)
            && VideoGenerator.ValueEquals(other.VideoGenerator)
            && VideoOverlays.ValueEquals(other.VideoOverlays)
            && VideoSelector.ValueEquals(other.VideoSelector)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AdvancedInputFilter);
        hash.AddValue(AdvancedInputFilterSettings);
        hash.AddValue(AudioSelectorGroups);
        hash.AddValue(AudioSelectors);
        hash.AddValue(CaptionSelectors);
        hash.AddValue(Crop);
        hash.AddValue(DeblockFilter);
        hash.AddValue(DecryptionSettings);
        hash.AddValue(DenoiseFilter);
        hash.AddValue(DolbyVisionMetadataXml);
        hash.AddValue(DynamicAudioSelectors);
        hash.AddValue(FileInput);
        hash.AddValue(FilterEnable);
        hash.AddValue(FilterStrength);
        hash.AddValue(ImageInserter);
        hash.AddValue(InputClippings);
        hash.AddValue(InputScanType);
        hash.AddValue(MultiViewSettings);
        hash.AddValue(Position);
        hash.AddValue(ProgramNumber);
        hash.AddValue(PsiControl);
        hash.AddValue(SupplementalImps);
        hash.AddValue(TamsSettings);
        hash.AddValue(TimecodeSource);
        hash.AddValue(TimecodeStart);
        hash.AddValue(VideoGenerator);
        hash.AddValue(VideoOverlays);
        hash.AddValue(VideoSelector);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
