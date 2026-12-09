using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Models;

public record M2TsSettings
{
    /// <summary>
    /// Selects between the DVB and ATSC buffer models for Dolby Digital audio.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AudioBufferModel")]
    public AudioBufferModel? AudioBufferModel { get; init; }

    /// <summary>
    /// Specify this setting only when your output will be consumed by a downstream repackaging workflow that is sensitive to very small duration differences between video and audio. For this situation, choose Match video duration. In all other cases, keep the default value, Default codec duration. When you choose Match video duration, MediaConvert pads the output audio streams with silence or trims them to ensure that the total duration of each audio stream is at least as long as the total duration of the video stream. After padding or trimming, the audio stream duration is no more than one frame lon
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AudioDuration")]
    public AudioDuration? AudioDuration { get; init; }

    /// <summary>
    /// The number of audio frames to insert for each PES packet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AudioFramesPerPes")]
    public int? AudioFramesPerPes { get; init; }

    /// <summary>
    /// Specify the packet identifiers (PIDs) for any elementary audio streams you include in this output. Specify multiple PIDs as a JSON array. Default is the range 482-492.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AudioPids")]
    public IReadOnlyList<int>? AudioPids { get; init; }

    /// <summary>
    /// Manually specify the difference in PTS offset that will be applied to the audio track, in seconds or milliseconds, when you set PTS offset to Seconds or Milliseconds. Enter an integer from -10000 to 10000. Leave blank to keep the default value 0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AudioPtsOffsetDelta")]
    public int? AudioPtsOffsetDelta { get; init; }

    /// <summary>
    /// Specify the output bitrate of the transport stream in bits per second. Setting to 0 lets the muxer automatically determine the appropriate bitrate. Other common values are 3750000, 7500000, and 15000000.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Bitrate")]
    public int? Bitrate { get; init; }

    /// <summary>
    /// Controls what buffer model to use for accurate interleaving. If set to MULTIPLEX, use multiplex buffer model. If set to NONE, this can lead to lower latency, but low-memory devices may not be able to play back the stream without interruptions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BufferModel")]
    public BufferModel? BufferModel { get; init; }

    /// <summary>
    /// If you select ALIGN_TO_VIDEO, MediaConvert writes captions and data packets with Presentation Timestamp (PTS) values greater than or equal to the first video packet PTS (MediaConvert drops captions and data packets with lesser PTS values). Keep the default value to allow all PTS values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataPTSControl")]
    public DataPtsControl? DataPtsControl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DvbNitSettings")]
    public DvbNitSettings? DvbNitSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DvbSdtSettings")]
    public DvbSdtSettings? DvbSdtSettings { get; init; }

    /// <summary>
    /// Specify the packet identifiers (PIDs) for DVB subtitle data included in this output. Specify multiple PIDs as a JSON array. Default is the range 460-479.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DvbSubPids")]
    public IReadOnlyList<int>? DvbSubPids { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DvbTdtSettings")]
    public DvbTdtSettings? DvbTdtSettings { get; init; }

    /// <summary>
    /// Specify the packet identifier (PID) for DVB teletext data you include in this output. Default is 499.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DvbTeletextPid")]
    public int? DvbTeletextPid { get; init; }

    /// <summary>
    /// When set to VIDEO_AND_FIXED_INTERVALS, audio EBP markers will be added to partitions 3 and 4. The interval between these additional markers will be fixed, and will be slightly shorter than the video EBP marker interval. When set to VIDEO_INTERVAL, these additional markers will not be inserted. Only applicable when EBP segmentation markers are is selected (segmentationMarkers is EBP or EBP_LEGACY).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbpAudioInterval")]
    public EbpAudioInterval? EbpAudioInterval { get; init; }

    /// <summary>
    /// Selects which PIDs to place EBP markers on. They can either be placed only on the video PID, or on both the video PID and all audio PIDs. Only applicable when EBP segmentation markers are is selected (segmentationMarkers is EBP or EBP_LEGACY).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbpPlacement")]
    public EbpPlacement? EbpPlacement { get; init; }

    /// <summary>
    /// Controls whether to include the ES Rate field in the PES header.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EsRateInPes")]
    public EsRateInPes? EsRateInPes { get; init; }

    /// <summary>
    /// Keep the default value unless you know that your audio EBP markers are incorrectly appearing before your video EBP markers. To correct this problem, set this value to Force.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ForceTsVideoEbpOrder")]
    public ForceTsVideoEbpOrder? ForceTsVideoEbpOrder { get; init; }

    /// <summary>
    /// The length, in seconds, of each fragment. Only used with EBP markers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FragmentTime")]
    public double? FragmentTime { get; init; }

    /// <summary>
    /// To include key-length-value metadata in this output: Set KLV metadata insertion to Passthrough. MediaConvert reads KLV metadata present in your input and passes it through to the output transport stream. To exclude this KLV metadata: Set KLV metadata insertion to None or leave blank.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KlvMetadata")]
    public KlvMetadataM2TsSettings? KlvMetadata { get; init; }

    /// <summary>
    /// Specify the maximum time, in milliseconds, between Program Clock References (PCRs) inserted into the transport stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxPcrInterval")]
    public int? MaxPcrInterval { get; init; }

    /// <summary>
    /// When set, enforces that Encoder Boundary Points do not come within the specified time interval of each other by looking ahead at input video. If another EBP is going to come in within the specified time interval, the current EBP is not emitted, and the segment is "stretched" to the next marker. The lookahead value does not add latency to the system. The Live Event must be configured elsewhere to create sufficient latency to make the lookahead accurate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinEbpInterval")]
    public int? MinEbpInterval { get; init; }

    /// <summary>
    /// If INSERT, Nielsen inaudible tones for media tracking will be detected in the input audio and an equivalent ID3 tag will be inserted in the output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NielsenId3")]
    public NielsenId3? NielsenId3 { get; init; }

    /// <summary>
    /// Value in bits per second of extra null packets to insert into the transport stream. This can be used if a downstream encryption system requires periodic null packets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NullPacketBitrate")]
    public double? NullPacketBitrate { get; init; }

    /// <summary>
    /// The number of milliseconds between instances of this table in the output transport stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PatInterval")]
    public int? PatInterval { get; init; }

    /// <summary>
    /// When set to PCR_EVERY_PES_PACKET, a Program Clock Reference value is inserted for every Packetized Elementary Stream (PES) header. This is effective only when the PCR PID is the same as the video or audio elementary stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PcrControl")]
    public PcrControl? PcrControl { get; init; }

    /// <summary>
    /// Specify the packet identifier (PID) for the program clock reference (PCR) in this output. If you do not specify a value, the service will use the value for Video PID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PcrPid")]
    public int? PcrPid { get; init; }

    /// <summary>
    /// Specify the number of milliseconds between instances of the program map table (PMT) in the output transport stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PmtInterval")]
    public int? PmtInterval { get; init; }

    /// <summary>
    /// Specify the packet identifier (PID) for the program map table (PMT) itself. Default is 480.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PmtPid")]
    public int? PmtPid { get; init; }

    /// <summary>
    /// Specify whether MediaConvert automatically attempts to prevent decoder buffer underflows in your transport stream output. Use if you are seeing decoder buffer underflows in your output and are unable to increase your transport stream's bitrate. For most workflows: We recommend that you keep the default value, Disabled. To prevent decoder buffer underflows in your output, when possible: Choose Enabled. Note that if MediaConvert prevents a decoder buffer underflow in your output, output video quality is reduced and your job will take longer to complete.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreventBufferUnderflow")]
    public PreventBufferUnderflow? PreventBufferUnderflow { get; init; }

    /// <summary>
    /// Specify the packet identifier (PID) of the private metadata stream. Default is 503.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateMetadataPid")]
    public int? PrivateMetadataPid { get; init; }

    /// <summary>
    /// Use Program number to specify the program number used in the program map table (PMT) for this output. Default is 1. Program numbers and program map tables are parts of MPEG-2 transport stream containers, used for organizing data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProgramNumber")]
    public int? ProgramNumber { get; init; }

    /// <summary>
    /// Manually specify the initial PTS offset, in seconds, when you set PTS offset to Seconds. Enter an integer from 0 to 3600. Leave blank to keep the default value 2.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PtsOffset")]
    public int? PtsOffset { get; init; }

    /// <summary>
    /// Specify the initial presentation timestamp (PTS) offset for your transport stream output. To let MediaConvert automatically determine the initial PTS offset: Keep the default value, Auto. We recommend that you choose Auto for the widest player compatibility. The initial PTS will be at least two seconds and vary depending on your output's bitrate, HRD buffer size and HRD buffer initial fill percentage. To manually specify an initial PTS offset: Choose Seconds or Milliseconds. Then specify the number of seconds or milliseconds with PTS offset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PtsOffsetMode")]
    public PtsOffsetMode? PtsOffsetMode { get; init; }

    /// <summary>
    /// When set to CBR, inserts null packets into transport stream to fill specified bitrate. When set to VBR, the bitrate setting acts as the maximum bitrate, but the output will not be padded up to that bitrate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RateMode")]
    public RateMode? RateMode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Scte35Esam")]
    public M2TsScte35Esam? Scte35Esam { get; init; }

    /// <summary>
    /// Specify the packet identifier (PID) of the SCTE-35 stream in the transport stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Scte35Pid")]
    public int? Scte35Pid { get; init; }

    /// <summary>
    /// For SCTE-35 markers from your input-- Choose Passthrough if you want SCTE-35 markers that appear in your input to also appear in this output. Choose None if you don't want SCTE-35 markers in this output. When your input is an HLS manifest, choose Manifest cues to pass through CUE markers in your HLS manifest as segment boundaries and SCTE-35 markers in this output at each EXT-X-CUE-OUT splice point in the input manifest. For SCTE-35 markers from an ESAM XML document-- Choose None. Also provide the ESAM XML as a string in the setting Signal processing notification XML. Also enable ESAM SCTE-35
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Scte35Source")]
    public Scte35SourceM2TsSettings? Scte35Source { get; init; }

    /// <summary>
    /// Inserts segmentation markers at each segmentation_time period. rai_segstart sets the Random Access Indicator bit in the adaptation field. rai_adapt sets the RAI bit and adds the current timecode in the private data bytes. psi_segstart inserts PAT and PMT tables at the start of segments. ebp adds Encoder Boundary Point information to the adaptation field as per OpenCable specification OC-SP-EBP-I01-130118. ebp_legacy adds Encoder Boundary Point information to the adaptation field using a legacy proprietary format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SegmentationMarkers")]
    public SegmentationMarkers? SegmentationMarkers { get; init; }

    /// <summary>
    /// The segmentation style parameter controls how segmentation markers are inserted into the transport stream. With avails, it is possible that segments may be truncated, which can influence where future segmentation markers are inserted. When a segmentation style of "reset_cadence" is selected and a segment is truncated due to an avail, we will reset the segmentation cadence. This means the subsequent segment will have a duration of of $segmentation_time seconds. When a segmentation style of "maintain_cadence" is selected and a segment is truncated due to an avail, we will not reset the segmentat
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SegmentationStyle")]
    public SegmentationStyle? SegmentationStyle { get; init; }

    /// <summary>
    /// Specify the length, in seconds, of each segment. Required unless markers is set to _none_.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SegmentationTime")]
    public double? SegmentationTime { get; init; }

    /// <summary>
    /// Packet Identifier (PID) of the ID3 metadata stream in the transport stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimedMetadataPid")]
    public int? TimedMetadataPid { get; init; }

    /// <summary>
    /// Specify the ID for the transport stream itself in the program map table for this output. Transport stream IDs and program map tables are parts of MPEG-2 transport stream containers, used for organizing data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransportStreamId")]
    public int? TransportStreamId { get; init; }

    /// <summary>
    /// Specify the packet identifier (PID) of the elementary video stream in the transport stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VideoPid")]
    public int? VideoPid { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(M2TsSettings? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AudioBufferModel.ValueEquals(other.AudioBufferModel)
            && AudioDuration.ValueEquals(other.AudioDuration)
            && AudioFramesPerPes.ValueEquals(other.AudioFramesPerPes)
            && AudioPids.ValueEquals(other.AudioPids)
            && AudioPtsOffsetDelta.ValueEquals(other.AudioPtsOffsetDelta)
            && Bitrate.ValueEquals(other.Bitrate)
            && BufferModel.ValueEquals(other.BufferModel)
            && DataPtsControl.ValueEquals(other.DataPtsControl)
            && DvbNitSettings.ValueEquals(other.DvbNitSettings)
            && DvbSdtSettings.ValueEquals(other.DvbSdtSettings)
            && DvbSubPids.ValueEquals(other.DvbSubPids)
            && DvbTdtSettings.ValueEquals(other.DvbTdtSettings)
            && DvbTeletextPid.ValueEquals(other.DvbTeletextPid)
            && EbpAudioInterval.ValueEquals(other.EbpAudioInterval)
            && EbpPlacement.ValueEquals(other.EbpPlacement)
            && EsRateInPes.ValueEquals(other.EsRateInPes)
            && ForceTsVideoEbpOrder.ValueEquals(other.ForceTsVideoEbpOrder)
            && FragmentTime.ValueEquals(other.FragmentTime)
            && KlvMetadata.ValueEquals(other.KlvMetadata)
            && MaxPcrInterval.ValueEquals(other.MaxPcrInterval)
            && MinEbpInterval.ValueEquals(other.MinEbpInterval)
            && NielsenId3.ValueEquals(other.NielsenId3)
            && NullPacketBitrate.ValueEquals(other.NullPacketBitrate)
            && PatInterval.ValueEquals(other.PatInterval)
            && PcrControl.ValueEquals(other.PcrControl)
            && PcrPid.ValueEquals(other.PcrPid)
            && PmtInterval.ValueEquals(other.PmtInterval)
            && PmtPid.ValueEquals(other.PmtPid)
            && PreventBufferUnderflow.ValueEquals(other.PreventBufferUnderflow)
            && PrivateMetadataPid.ValueEquals(other.PrivateMetadataPid)
            && ProgramNumber.ValueEquals(other.ProgramNumber)
            && PtsOffset.ValueEquals(other.PtsOffset)
            && PtsOffsetMode.ValueEquals(other.PtsOffsetMode)
            && RateMode.ValueEquals(other.RateMode)
            && Scte35Esam.ValueEquals(other.Scte35Esam)
            && Scte35Pid.ValueEquals(other.Scte35Pid)
            && Scte35Source.ValueEquals(other.Scte35Source)
            && SegmentationMarkers.ValueEquals(other.SegmentationMarkers)
            && SegmentationStyle.ValueEquals(other.SegmentationStyle)
            && SegmentationTime.ValueEquals(other.SegmentationTime)
            && TimedMetadataPid.ValueEquals(other.TimedMetadataPid)
            && TransportStreamId.ValueEquals(other.TransportStreamId)
            && VideoPid.ValueEquals(other.VideoPid)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AudioBufferModel);
        hash.AddValue(AudioDuration);
        hash.AddValue(AudioFramesPerPes);
        hash.AddValue(AudioPids);
        hash.AddValue(AudioPtsOffsetDelta);
        hash.AddValue(Bitrate);
        hash.AddValue(BufferModel);
        hash.AddValue(DataPtsControl);
        hash.AddValue(DvbNitSettings);
        hash.AddValue(DvbSdtSettings);
        hash.AddValue(DvbSubPids);
        hash.AddValue(DvbTdtSettings);
        hash.AddValue(DvbTeletextPid);
        hash.AddValue(EbpAudioInterval);
        hash.AddValue(EbpPlacement);
        hash.AddValue(EsRateInPes);
        hash.AddValue(ForceTsVideoEbpOrder);
        hash.AddValue(FragmentTime);
        hash.AddValue(KlvMetadata);
        hash.AddValue(MaxPcrInterval);
        hash.AddValue(MinEbpInterval);
        hash.AddValue(NielsenId3);
        hash.AddValue(NullPacketBitrate);
        hash.AddValue(PatInterval);
        hash.AddValue(PcrControl);
        hash.AddValue(PcrPid);
        hash.AddValue(PmtInterval);
        hash.AddValue(PmtPid);
        hash.AddValue(PreventBufferUnderflow);
        hash.AddValue(PrivateMetadataPid);
        hash.AddValue(ProgramNumber);
        hash.AddValue(PtsOffset);
        hash.AddValue(PtsOffsetMode);
        hash.AddValue(RateMode);
        hash.AddValue(Scte35Esam);
        hash.AddValue(Scte35Pid);
        hash.AddValue(Scte35Source);
        hash.AddValue(SegmentationMarkers);
        hash.AddValue(SegmentationStyle);
        hash.AddValue(SegmentationTime);
        hash.AddValue(TimedMetadataPid);
        hash.AddValue(TransportStreamId);
        hash.AddValue(VideoPid);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
