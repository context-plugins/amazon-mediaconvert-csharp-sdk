using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Models;

public record HlsGroupSettings
{
    /// <summary>
    /// Choose one or more ad marker types to decorate your Apple HLS manifest. This setting does not determine whether SCTE-35 markers appear in the outputs themselves.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdMarkers")]
    public IReadOnlyList<AdMarker>? AdMarkers { get; init; }

    /// <summary>
    /// By default, the service creates one top-level .m3u8 HLS manifest for each HLS output group in your job. This default manifest references every output in the output group. To create additional top-level manifests that reference a subset of the outputs in the output group, specify a list of them here.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalManifests")]
    public IReadOnlyList<HlsAdditionalManifest>? AdditionalManifests { get; init; }

    /// <summary>
    /// Ignore this setting unless you are using FairPlay DRM with Verimatrix and you encounter playback issues. Keep the default value, Include, to output audio-only headers. Choose Exclude to remove the audio-only headers from your audio segments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AudioOnlyHeader")]
    public AudioOnlyHeader? AudioOnlyHeader { get; init; }

    /// <summary>
    /// A partial URI prefix that will be prepended to each output in the media .m3u8 file. Can be used if base manifest is delivered from a different URL than the main .m3u8 file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BaseUrl")]
    public string? BaseUrl { get; init; }

    /// <summary>
    /// Language to be used on Caption outputs
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CaptionLanguageMappings")]
    public IReadOnlyList<HlsCaptionLanguageMapping>? CaptionLanguageMappings { get; init; }

    /// <summary>
    /// Applies only to 608 Embedded output captions. Insert: Include CLOSED-CAPTIONS lines in the manifest. Specify at least one language in the CC1 Language Code field. One CLOSED-CAPTION line is added for each Language Code you specify. Make sure to specify the languages in the order in which they appear in the original source (if the source is embedded format) or the order of the caption selectors (if the source is other than embedded). Otherwise, languages in the manifest will not match up properly with the output captions. None: Include CLOSED-CAPTIONS=NONE line in the manifest. Omit: Omit any C
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CaptionLanguageSetting")]
    public CaptionLanguageSetting? CaptionLanguageSetting { get; init; }

    /// <summary>
    /// Set Caption segment length control to Match video to create caption segments that align with the video segments from the first video output in this output group. For example, if the video segments are 2 seconds long, your WebVTT segments will also be 2 seconds long. Keep the default setting, Large segments to create caption segments that are 300 seconds long.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CaptionSegmentLengthControl")]
    public CaptionSegmentLengthControl? CaptionSegmentLengthControl { get; init; }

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
    /// Use Destination to specify the S3 output location and the output filename base. Destination accepts format identifiers. If you do not specify the base filename in the URI, the service will use the filename of the input file. If your job has multiple inputs, the service uses the filename of the first input file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Destination")]
    public string? Destination { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationSettings")]
    public DestinationSettings? DestinationSettings { get; init; }

    /// <summary>
    /// Indicates whether segments should be placed in subdirectories.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DirectoryStructure")]
    public DirectoryStructure? DirectoryStructure { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Encryption")]
    public HlsEncryptionSettings? Encryption { get; init; }

    /// <summary>
    /// Specify whether MediaConvert generates images for trick play. Keep the default value, None, to not generate any images. Choose Thumbnail to generate tiled thumbnails. Choose Thumbnail and full frame to generate tiled thumbnails and full-resolution images of single frames. Choose Advanced to customize thumbnail and tile settings for a single trick play variant. Choose Variants to specify multiple trick play variants, each with its own thumbnail and tile settings. MediaConvert creates a child manifest for each set of images that you generate and adds corresponding entries to the parent manifest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageBasedTrickPlay")]
    public ImageBasedTrickPlayHlsGroupSettings? ImageBasedTrickPlay { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageBasedTrickPlaySettings")]
    public HlsImageBasedTrickPlaySettings? ImageBasedTrickPlaySettings { get; init; }

    /// <summary>
    /// Specify multiple image-based trick play variants. Each entry creates a separate set of JPEG tile images with its own resolution, tile layout, and cadence settings. Set imageBasedTrickPlay to VARIANTS when using this setting.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageBasedTrickPlayVariants")]
    public IReadOnlyList<HlsImageBasedTrickPlayVariant>? ImageBasedTrickPlayVariants { get; init; }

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
    /// Keep this setting at the default value of 0, unless you are troubleshooting a problem with how devices play back the end of your video asset. If you know that player devices are hanging on the final segment of your video because the length of your final segment is too short, use this setting to specify a minimum final segment length, in seconds. Choose a value that is greater than or equal to 1 and less than your segment length. When you specify a value for this setting, the encoder will combine any final segment that is shorter than the length that you specify with the previous segment. For e
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinFinalSegmentLength")]
    public double? MinFinalSegmentLength { get; init; }

    /// <summary>
    /// When set, Minimum Segment Size is enforced by looking ahead and back within the specified range for a nearby avail and extending the segment size if needed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinSegmentLength")]
    public int? MinSegmentLength { get; init; }

    /// <summary>
    /// Indicates whether the .m3u8 manifest file should be generated for this HLS output group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutputSelection")]
    public OutputSelection? OutputSelection { get; init; }

    /// <summary>
    /// Includes or excludes EXT-X-PROGRAM-DATE-TIME tag in .m3u8 manifest files. The value is calculated as follows: either the program date and time are initialized using the input timecode source, or the time is initialized using the input timecode source and the date is initialized using the timestamp_offset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProgramDateTime")]
    public ProgramDateTime? ProgramDateTime { get; init; }

    /// <summary>
    /// Period of insertion of EXT-X-PROGRAM-DATE-TIME entry, in seconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProgramDateTimePeriod")]
    public int? ProgramDateTimePeriod { get; init; }

    /// <summary>
    /// Specify whether MediaConvert generates HLS manifests while your job is running or when your job is complete. To generate HLS manifests while your job is running: Choose Enabled. Use if you want to play back your content as soon as it's available. MediaConvert writes the parent and child manifests after the first three media segments are written to your destination S3 bucket. It then writes new updated manifests after each additional segment is written. The parent manifest includes the latest BANDWIDTH and AVERAGE-BANDWIDTH attributes, and child manifests include the latest available media segm
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProgressiveWriteHlsManifest")]
    public ProgressiveWriteHlsManifest? ProgressiveWriteHlsManifest { get; init; }

    /// <summary>
    /// When set to SINGLE_FILE, emits program as a single media resource (.ts) file, uses #EXT-X-BYTERANGE tags to index segment for playback.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SegmentControl")]
    public SegmentControlHlsGroupSettings? SegmentControl { get; init; }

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
    /// Specify the number of segments to write to a subdirectory before starting a new one. You must also set Directory structure to Subdirectory per stream for this setting to have an effect.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SegmentsPerSubdirectory")]
    public int? SegmentsPerSubdirectory { get; init; }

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
    /// Specify the type of the ID3 frame to use for ID3 timestamps in your output. To include ID3 timestamps: Specify PRIV or TDRL and set ID3 metadata to Passthrough. To exclude ID3 timestamps: Set ID3 timestamp frame type to None.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimedMetadataId3Frame")]
    public TimedMetadataId3Frame? TimedMetadataId3Frame { get; init; }

    /// <summary>
    /// Specify the interval in seconds to write ID3 timestamps in your output. The first timestamp starts at the output timecode and date, and increases incrementally with each ID3 timestamp. To use the default interval of 10 seconds: Leave blank. To include this metadata in your output: Set ID3 timestamp frame type to PRIV or TDRL, and set ID3 metadata to Passthrough.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimedMetadataId3Period")]
    public int? TimedMetadataId3Period { get; init; }

    /// <summary>
    /// Provides an extra millisecond delta offset to fine tune the timestamps.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimestampDeltaMilliseconds")]
    public int? TimestampDeltaMilliseconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HlsGroupSettings? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AdMarkers.ValueEquals(other.AdMarkers)
            && AdditionalManifests.ValueEquals(other.AdditionalManifests)
            && AudioOnlyHeader.ValueEquals(other.AudioOnlyHeader)
            && BaseUrl.ValueEquals(other.BaseUrl)
            && CaptionLanguageMappings.ValueEquals(other.CaptionLanguageMappings)
            && CaptionLanguageSetting.ValueEquals(other.CaptionLanguageSetting)
            && CaptionSegmentLengthControl.ValueEquals(other.CaptionSegmentLengthControl)
            && ClientCache.ValueEquals(other.ClientCache)
            && CodecSpecification.ValueEquals(other.CodecSpecification)
            && Destination.ValueEquals(other.Destination)
            && DestinationSettings.ValueEquals(other.DestinationSettings)
            && DirectoryStructure.ValueEquals(other.DirectoryStructure)
            && Encryption.ValueEquals(other.Encryption)
            && ImageBasedTrickPlay.ValueEquals(other.ImageBasedTrickPlay)
            && ImageBasedTrickPlaySettings.ValueEquals(other.ImageBasedTrickPlaySettings)
            && ImageBasedTrickPlayVariants.ValueEquals(other.ImageBasedTrickPlayVariants)
            && ManifestCompression.ValueEquals(other.ManifestCompression)
            && ManifestDurationFormat.ValueEquals(other.ManifestDurationFormat)
            && MinFinalSegmentLength.ValueEquals(other.MinFinalSegmentLength)
            && MinSegmentLength.ValueEquals(other.MinSegmentLength)
            && OutputSelection.ValueEquals(other.OutputSelection)
            && ProgramDateTime.ValueEquals(other.ProgramDateTime)
            && ProgramDateTimePeriod.ValueEquals(other.ProgramDateTimePeriod)
            && ProgressiveWriteHlsManifest.ValueEquals(other.ProgressiveWriteHlsManifest)
            && SegmentControl.ValueEquals(other.SegmentControl)
            && SegmentLength.ValueEquals(other.SegmentLength)
            && SegmentLengthControl.ValueEquals(other.SegmentLengthControl)
            && SegmentsPerSubdirectory.ValueEquals(other.SegmentsPerSubdirectory)
            && StreamInfResolution.ValueEquals(other.StreamInfResolution)
            && TargetDurationCompatibilityMode.ValueEquals(other.TargetDurationCompatibilityMode)
            && TimedMetadataId3Frame.ValueEquals(other.TimedMetadataId3Frame)
            && TimedMetadataId3Period.ValueEquals(other.TimedMetadataId3Period)
            && TimestampDeltaMilliseconds.ValueEquals(other.TimestampDeltaMilliseconds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AdMarkers);
        hash.AddValue(AdditionalManifests);
        hash.AddValue(AudioOnlyHeader);
        hash.AddValue(BaseUrl);
        hash.AddValue(CaptionLanguageMappings);
        hash.AddValue(CaptionLanguageSetting);
        hash.AddValue(CaptionSegmentLengthControl);
        hash.AddValue(ClientCache);
        hash.AddValue(CodecSpecification);
        hash.AddValue(Destination);
        hash.AddValue(DestinationSettings);
        hash.AddValue(DirectoryStructure);
        hash.AddValue(Encryption);
        hash.AddValue(ImageBasedTrickPlay);
        hash.AddValue(ImageBasedTrickPlaySettings);
        hash.AddValue(ImageBasedTrickPlayVariants);
        hash.AddValue(ManifestCompression);
        hash.AddValue(ManifestDurationFormat);
        hash.AddValue(MinFinalSegmentLength);
        hash.AddValue(MinSegmentLength);
        hash.AddValue(OutputSelection);
        hash.AddValue(ProgramDateTime);
        hash.AddValue(ProgramDateTimePeriod);
        hash.AddValue(ProgressiveWriteHlsManifest);
        hash.AddValue(SegmentControl);
        hash.AddValue(SegmentLength);
        hash.AddValue(SegmentLengthControl);
        hash.AddValue(SegmentsPerSubdirectory);
        hash.AddValue(StreamInfResolution);
        hash.AddValue(TargetDurationCompatibilityMode);
        hash.AddValue(TimedMetadataId3Frame);
        hash.AddValue(TimedMetadataId3Period);
        hash.AddValue(TimestampDeltaMilliseconds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
