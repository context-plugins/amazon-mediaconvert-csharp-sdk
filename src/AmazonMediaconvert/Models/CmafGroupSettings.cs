using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Models;

public record CmafGroupSettings
{
    /// <summary>
    /// By default, the service creates one top-level .m3u8 HLS manifest and one top -level .mpd DASH manifest for each CMAF output group in your job. These default manifests reference every output in the output group. To create additional top-level manifests that reference a subset of the outputs in the output group, specify a list of them here. For each additional manifest that you specify, the service creates one HLS manifest and one DASH manifest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalManifests")]
    public IReadOnlyList<CmafAdditionalManifest>? AdditionalManifests { get; init; }

    /// <summary>
    /// A partial URI prefix that will be put in the manifest file at the top level BaseURL element. Can be used if streams are delivered from a different URL than the manifest file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BaseUrl")]
    public string? BaseUrl { get; init; }

    /// <summary>
    /// Disable this setting only when your workflow requires the #EXT-X-ALLOW-CACHE:no tag. Otherwise, keep the default value Enabled and control caching in your video distribution set up. For example, use the Cache-Control http header.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientCache")]
    public ClientCache? ClientCache { get; init; }

    /// <summary>
    /// Specification to use (RFC-6381 or the default RFC-4281) during m3u8 playlist generation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CodecSpecification")]
    public CodecSpecification? CodecSpecification { get; init; }

    /// <summary>
    /// Specify additional criteria for partitioning video outputs into separate AdaptationSets. These criteria are applied on top of the grouping produced by DashManifestStyle.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DashAdaptationSetGrouping")]
    public IReadOnlyList<DashAdaptationSetGrouping>? DashAdaptationSetGrouping { get; init; }

    /// <summary>
    /// Specify whether MediaConvert generates I-frame only video segments for DASH trick play, also known as trick mode. When specified, the I-frame only video segments are included within an additional AdaptationSet in your DASH output manifest. To generate I-frame only video segments: Enter a name as a text string, up to 256 character long. This name is appended to the end of this output group's base filename, that you specify as part of your destination URI, and used for the I-frame only video segment files. You may also include format identifiers. For more information, see: https://docs.aws.amazo
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DashIFrameTrickPlayNameModifier")]
    public string? DashIFrameTrickPlayNameModifier { get; init; }

    /// <summary>
    /// Specify how MediaConvert writes SegmentTimeline in your output DASH manifest. To write a SegmentTimeline for outputs that you also specify a Name modifier for: Keep the default value, Basic. Note that if you do not specify a name modifier for an output, MediaConvert will not write a SegmentTimeline for it. To write a common SegmentTimeline in the video AdaptationSet: Choose Compact. Note that MediaConvert will still write a SegmentTimeline in any Representation that does not share a common timeline. To write a video AdaptationSet for each different output framerate, and a common SegmentTimelin
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DashManifestStyle")]
    public DashManifestStyle? DashManifestStyle { get; init; }

    /// <summary>
    /// Use Destination to specify the S3 output location and the output filename base. Destination accepts format identifiers. If you do not specify the base filename in the URI, the service will use the filename of the input file. If your job has multiple inputs, the service uses the filename of the first input file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Destination")]
    public string? Destination { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationSettings")]
    public DestinationSettings? DestinationSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Encryption")]
    public CmafEncryptionSettings? Encryption { get; init; }

    /// <summary>
    /// Specify the length, in whole seconds, of the mp4 fragments. When you don't specify a value, MediaConvert defaults to 2. Related setting: Use Fragment length control to specify whether the encoder enforces this value strictly.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FragmentLength")]
    public int? FragmentLength { get; init; }

    /// <summary>
    /// Specify whether MediaConvert generates images for trick play. Keep the default value, None, to not generate any images. Choose Thumbnail to generate tiled thumbnails. Choose Thumbnail and full frame to generate tiled thumbnails and full-resolution images of single frames. Choose Advanced to customize thumbnail and tile settings for a single trick play variant. Choose Variants to specify multiple trick play variants, each with its own thumbnail and tile settings. When you enable Write HLS manifest, MediaConvert creates a child manifest for each set of images that you generate and adds correspon
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageBasedTrickPlay")]
    public ImageBasedTrickPlay? ImageBasedTrickPlay { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageBasedTrickPlaySettings")]
    public CmafImageBasedTrickPlaySettings? ImageBasedTrickPlaySettings { get; init; }

    /// <summary>
    /// Specify multiple image-based trick play variants. Each entry creates a separate set of JPEG tile images with its own resolution, tile layout, and cadence settings. Set imageBasedTrickPlay to VARIANTS when using this setting.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageBasedTrickPlayVariants")]
    public IReadOnlyList<CmafImageBasedTrickPlayVariant>? ImageBasedTrickPlayVariants { get; init; }

    /// <summary>
    /// When set to GZIP, compresses HLS playlist.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManifestCompression")]
    public ManifestCompression? ManifestCompression { get; init; }

    /// <summary>
    /// Indicates whether the output manifest should use floating point values for segment duration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManifestDurationFormat")]
    public ManifestDurationFormat? ManifestDurationFormat { get; init; }

    /// <summary>
    /// Minimum time of initially buffered media that is needed to ensure smooth playout.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinBufferTime")]
    public int? MinBufferTime { get; init; }

    /// <summary>
    /// Keep this setting at the default value of 0, unless you are troubleshooting a problem with how devices play back the end of your video asset. If you know that player devices are hanging on the final segment of your video because the length of your final segment is too short, use this setting to specify a minimum final segment length, in seconds. Choose a value that is greater than or equal to 1 and less than your segment length. When you specify a value for this setting, the encoder will combine any final segment that is shorter than the length that you specify with the previous segment. For e
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinFinalSegmentLength")]
    public double? MinFinalSegmentLength { get; init; }

    /// <summary>
    /// Specify how the value for bandwidth is determined for each video Representation in your output MPD manifest. We recommend that you choose a MPD manifest bandwidth type that is compatible with your downstream player configuration. Max: Use the same value that you specify for Max bitrate in the video output, in bits per second. Average: Use the calculated average bitrate of the encoded video output, in bits per second.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MpdManifestBandwidthType")]
    public MpdManifestBandwidthType? MpdManifestBandwidthType { get; init; }

    /// <summary>
    /// Specify whether your DASH profile is on-demand or main. When you choose Main profile, the service signals urn:mpeg:dash:profile:isoff-main:2011 in your .mpd DASH manifest. When you choose On-demand, the service signals urn:mpeg:dash:profile:isoff-on-demand:2011 in your .mpd. When you choose On-demand, you must also set the output group setting Segment control to Single file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MpdProfile")]
    public MpdProfile? MpdProfile { get; init; }

    /// <summary>
    /// Use this setting only when your output video stream has B-frames, which causes the initial presentation time stamp (PTS) to be offset from the initial decode time stamp (DTS). Specify how MediaConvert handles PTS when writing time stamps in output DASH manifests. Choose Match initial PTS when you want MediaConvert to use the initial PTS as the first time stamp in the manifest. Choose Zero-based to have MediaConvert ignore the initial PTS in the video stream and instead write the initial time stamp as zero in the manifest. For outputs that don't have B-frames, the time stamps in your DASH manif
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PtsOffsetHandlingForBFrames")]
    public PtsOffsetHandlingForBFrames? PtsOffsetHandlingForBFrames { get; init; }

    /// <summary>
    /// When set to SINGLE_FILE, a single output file is generated, which is internally segmented using the Fragment Length and Segment Length. When set to SEGMENTED_FILES, separate segment files will be created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SegmentControl")]
    public SegmentControl? SegmentControl { get; init; }

    /// <summary>
    /// Specify the length, in whole seconds, of each segment. When you don't specify a value, MediaConvert defaults to 10. Related settings: Use Segment length control to specify whether the encoder enforces this value strictly. Use Segment control to specify whether MediaConvert creates separate segment files or one content file that has metadata to mark the segment boundaries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SegmentLength")]
    public int? SegmentLength { get; init; }

    /// <summary>
    /// Specify how you want MediaConvert to determine segment lengths in this output group. To use the exact value that you specify under Segment length: Choose Exact. Note that this might result in additional I-frames in the output GOP. To create segment lengths that are a multiple of the GOP: Choose Multiple of GOP. MediaConvert will round up the segment lengths to match the next GOP boundary. To have MediaConvert automatically determine a segment duration that is a multiple of both the audio packets and the frame rates: Choose Match. When you do, also specify a target segment duration under Segmen
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SegmentLengthControl")]
    public SegmentLengthControl? SegmentLengthControl { get; init; }

    /// <summary>
    /// Include or exclude RESOLUTION attribute for video in EXT-X-STREAM-INF tag of variant manifest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StreamInfResolution")]
    public StreamInfResolution? StreamInfResolution { get; init; }

    /// <summary>
    /// When set to LEGACY, the segment target duration is always rounded up to the nearest integer value above its current value in seconds. When set to SPEC\\_COMPLIANT, the segment target duration is rounded up to the nearest integer value if fraction seconds are greater than or equal to 0.5 (&gt;= 0.5) and rounded down if less than 0.5 (&lt; 0.5). You may need to use LEGACY if your client needs to ensure that the target duration is always longer than the actual duration of the segment. Some older players may experience interrupted playback when the actual duration of a track in a segment is longer than
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetDurationCompatibilityMode")]
    public TargetDurationCompatibilityMode? TargetDurationCompatibilityMode { get; init; }

    /// <summary>
    /// Specify the video sample composition time offset mode in the output fMP4 TRUN box. For wider player compatibility, set Video composition offsets to Unsigned or leave blank. The earliest presentation time may be greater than zero, and sample composition time offsets will increment using unsigned integers. For strict fMP4 video and audio timing, set Video composition offsets to Signed. The earliest presentation time will be equal to zero, and sample composition time offsets will increment using signed integers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VideoCompositionOffsets")]
    public VideoCompositionOffsets? VideoCompositionOffsets { get; init; }

    /// <summary>
    /// When set to ENABLED, a DASH MPD manifest will be generated for this output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WriteDashManifest")]
    public WriteDashManifest? WriteDashManifest { get; init; }

    /// <summary>
    /// When set to ENABLED, an Apple HLS manifest will be generated for this output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WriteHlsManifest")]
    public WriteHlsManifest? WriteHlsManifest { get; init; }

    /// <summary>
    /// When you enable Precise segment duration in DASH manifests, your DASH manifest shows precise segment durations. The segment duration information appears inside the SegmentTimeline element, inside SegmentTemplate at the Representation level. When this feature isn't enabled, the segment durations in your DASH manifest are approximate. The segment duration information appears in the duration attribute of the SegmentTemplate element.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WriteSegmentTimelineInRepresentation")]
    public WriteSegmentTimelineInRepresentation? WriteSegmentTimelineInRepresentation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CmafGroupSettings? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AdditionalManifests.ValueEquals(other.AdditionalManifests)
            && BaseUrl.ValueEquals(other.BaseUrl)
            && ClientCache.ValueEquals(other.ClientCache)
            && CodecSpecification.ValueEquals(other.CodecSpecification)
            && DashAdaptationSetGrouping.ValueEquals(other.DashAdaptationSetGrouping)
            && DashIFrameTrickPlayNameModifier.ValueEquals(other.DashIFrameTrickPlayNameModifier)
            && DashManifestStyle.ValueEquals(other.DashManifestStyle)
            && Destination.ValueEquals(other.Destination)
            && DestinationSettings.ValueEquals(other.DestinationSettings)
            && Encryption.ValueEquals(other.Encryption)
            && FragmentLength.ValueEquals(other.FragmentLength)
            && ImageBasedTrickPlay.ValueEquals(other.ImageBasedTrickPlay)
            && ImageBasedTrickPlaySettings.ValueEquals(other.ImageBasedTrickPlaySettings)
            && ImageBasedTrickPlayVariants.ValueEquals(other.ImageBasedTrickPlayVariants)
            && ManifestCompression.ValueEquals(other.ManifestCompression)
            && ManifestDurationFormat.ValueEquals(other.ManifestDurationFormat)
            && MinBufferTime.ValueEquals(other.MinBufferTime)
            && MinFinalSegmentLength.ValueEquals(other.MinFinalSegmentLength)
            && MpdManifestBandwidthType.ValueEquals(other.MpdManifestBandwidthType)
            && MpdProfile.ValueEquals(other.MpdProfile)
            && PtsOffsetHandlingForBFrames.ValueEquals(other.PtsOffsetHandlingForBFrames)
            && SegmentControl.ValueEquals(other.SegmentControl)
            && SegmentLength.ValueEquals(other.SegmentLength)
            && SegmentLengthControl.ValueEquals(other.SegmentLengthControl)
            && StreamInfResolution.ValueEquals(other.StreamInfResolution)
            && TargetDurationCompatibilityMode.ValueEquals(other.TargetDurationCompatibilityMode)
            && VideoCompositionOffsets.ValueEquals(other.VideoCompositionOffsets)
            && WriteDashManifest.ValueEquals(other.WriteDashManifest)
            && WriteHlsManifest.ValueEquals(other.WriteHlsManifest)
            && WriteSegmentTimelineInRepresentation.ValueEquals(other.WriteSegmentTimelineInRepresentation)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AdditionalManifests);
        hash.AddValue(BaseUrl);
        hash.AddValue(ClientCache);
        hash.AddValue(CodecSpecification);
        hash.AddValue(DashAdaptationSetGrouping);
        hash.AddValue(DashIFrameTrickPlayNameModifier);
        hash.AddValue(DashManifestStyle);
        hash.AddValue(Destination);
        hash.AddValue(DestinationSettings);
        hash.AddValue(Encryption);
        hash.AddValue(FragmentLength);
        hash.AddValue(ImageBasedTrickPlay);
        hash.AddValue(ImageBasedTrickPlaySettings);
        hash.AddValue(ImageBasedTrickPlayVariants);
        hash.AddValue(ManifestCompression);
        hash.AddValue(ManifestDurationFormat);
        hash.AddValue(MinBufferTime);
        hash.AddValue(MinFinalSegmentLength);
        hash.AddValue(MpdManifestBandwidthType);
        hash.AddValue(MpdProfile);
        hash.AddValue(PtsOffsetHandlingForBFrames);
        hash.AddValue(SegmentControl);
        hash.AddValue(SegmentLength);
        hash.AddValue(SegmentLengthControl);
        hash.AddValue(StreamInfResolution);
        hash.AddValue(TargetDurationCompatibilityMode);
        hash.AddValue(VideoCompositionOffsets);
        hash.AddValue(WriteDashManifest);
        hash.AddValue(WriteHlsManifest);
        hash.AddValue(WriteSegmentTimelineInRepresentation);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
