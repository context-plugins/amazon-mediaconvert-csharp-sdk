using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Models;

public record M3U8Settings
{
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
    /// Packet Identifier (PID) of the elementary audio stream(s) in the transport stream. Multiple values are accepted, and can be entered in ranges and/or by comma separation.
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
    /// If you select ALIGN_TO_VIDEO, MediaConvert writes captions and data packets with Presentation Timestamp (PTS) values greater than or equal to the first video packet PTS (MediaConvert drops captions and data packets with lesser PTS values). Keep the default value AUTO to allow all PTS values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataPTSControl")]
    public DataPtsControlM3U8Settings? DataPtsControl { get; init; }

    /// <summary>
    /// Specify the maximum time, in milliseconds, between Program Clock References (PCRs) inserted into the transport stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxPcrInterval")]
    public int? MaxPcrInterval { get; init; }

    /// <summary>
    /// If INSERT, Nielsen inaudible tones for media tracking will be detected in the input audio and an equivalent ID3 tag will be inserted in the output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NielsenId3")]
    public NielsenId3? NielsenId3 { get; init; }

    /// <summary>
    /// The number of milliseconds between instances of this table in the output transport stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PatInterval")]
    public int? PatInterval { get; init; }

    /// <summary>
    /// When set to PCR_EVERY_PES_PACKET a Program Clock Reference value is inserted for every Packetized Elementary Stream (PES) header. This parameter is effective only when the PCR PID is the same as the video or audio elementary stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PcrControl")]
    public PcrControlM3U8Settings? PcrControl { get; init; }

    /// <summary>
    /// Packet Identifier (PID) of the Program Clock Reference (PCR) in the transport stream. When no value is given, the encoder will assign the same value as the Video PID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PcrPid")]
    public int? PcrPid { get; init; }

    /// <summary>
    /// The number of milliseconds between instances of this table in the output transport stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PmtInterval")]
    public int? PmtInterval { get; init; }

    /// <summary>
    /// Packet Identifier (PID) for the Program Map Table (PMT) in the transport stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PmtPid")]
    public int? PmtPid { get; init; }

    /// <summary>
    /// Packet Identifier (PID) of the private metadata stream in the transport stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateMetadataPid")]
    public int? PrivateMetadataPid { get; init; }

    /// <summary>
    /// The value of the program number field in the Program Map Table.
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
    /// Packet Identifier (PID) of the SCTE-35 stream in the transport stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Scte35Pid")]
    public int? Scte35Pid { get; init; }

    /// <summary>
    /// For SCTE-35 markers from your input-- Choose Passthrough if you want SCTE-35 markers that appear in your input to also appear in this output. Choose None if you don't want SCTE-35 markers in this output. For SCTE-35 markers from an ESAM XML document-- Choose None if you don't want manifest conditioning. Choose Passthrough and choose Ad markers if you do want manifest conditioning. In both cases, also provide the ESAM XML as a string in the setting Signal processing notification XML. For SCTE-35 markers from your input HLS manifest-- Choose Manifest cues to pass through CUE markers in your HLS
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Scte35Source")]
    public Scte35SourceM3U8Settings? Scte35Source { get; init; }

    /// <summary>
    /// Set ID3 metadata to Passthrough to include ID3 metadata in this output. This includes ID3 metadata from the following features: ID3 timestamp period, and Custom ID3 metadata inserter. To exclude this ID3 metadata in this output: set ID3 metadata to None or leave blank.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimedMetadata")]
    public TimedMetadataM3U8Settings? TimedMetadata { get; init; }

    /// <summary>
    /// Packet Identifier (PID) of the ID3 metadata stream in the transport stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimedMetadataPid")]
    public int? TimedMetadataPid { get; init; }

    /// <summary>
    /// The value of the transport stream ID field in the Program Map Table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransportStreamId")]
    public int? TransportStreamId { get; init; }

    /// <summary>
    /// Packet Identifier (PID) of the elementary video stream in the transport stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VideoPid")]
    public int? VideoPid { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(M3U8Settings? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AudioDuration.ValueEquals(other.AudioDuration)
            && AudioFramesPerPes.ValueEquals(other.AudioFramesPerPes)
            && AudioPids.ValueEquals(other.AudioPids)
            && AudioPtsOffsetDelta.ValueEquals(other.AudioPtsOffsetDelta)
            && DataPtsControl.ValueEquals(other.DataPtsControl)
            && MaxPcrInterval.ValueEquals(other.MaxPcrInterval)
            && NielsenId3.ValueEquals(other.NielsenId3)
            && PatInterval.ValueEquals(other.PatInterval)
            && PcrControl.ValueEquals(other.PcrControl)
            && PcrPid.ValueEquals(other.PcrPid)
            && PmtInterval.ValueEquals(other.PmtInterval)
            && PmtPid.ValueEquals(other.PmtPid)
            && PrivateMetadataPid.ValueEquals(other.PrivateMetadataPid)
            && ProgramNumber.ValueEquals(other.ProgramNumber)
            && PtsOffset.ValueEquals(other.PtsOffset)
            && PtsOffsetMode.ValueEquals(other.PtsOffsetMode)
            && Scte35Pid.ValueEquals(other.Scte35Pid)
            && Scte35Source.ValueEquals(other.Scte35Source)
            && TimedMetadata.ValueEquals(other.TimedMetadata)
            && TimedMetadataPid.ValueEquals(other.TimedMetadataPid)
            && TransportStreamId.ValueEquals(other.TransportStreamId)
            && VideoPid.ValueEquals(other.VideoPid)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AudioDuration);
        hash.AddValue(AudioFramesPerPes);
        hash.AddValue(AudioPids);
        hash.AddValue(AudioPtsOffsetDelta);
        hash.AddValue(DataPtsControl);
        hash.AddValue(MaxPcrInterval);
        hash.AddValue(NielsenId3);
        hash.AddValue(PatInterval);
        hash.AddValue(PcrControl);
        hash.AddValue(PcrPid);
        hash.AddValue(PmtInterval);
        hash.AddValue(PmtPid);
        hash.AddValue(PrivateMetadataPid);
        hash.AddValue(ProgramNumber);
        hash.AddValue(PtsOffset);
        hash.AddValue(PtsOffsetMode);
        hash.AddValue(Scte35Pid);
        hash.AddValue(Scte35Source);
        hash.AddValue(TimedMetadata);
        hash.AddValue(TimedMetadataPid);
        hash.AddValue(TransportStreamId);
        hash.AddValue(VideoPid);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
