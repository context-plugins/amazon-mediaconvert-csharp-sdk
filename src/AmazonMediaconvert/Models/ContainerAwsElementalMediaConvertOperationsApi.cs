using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Models;

public record ContainerAwsElementalMediaConvertOperationsApi
{
    /// <summary>
    /// The overall bit rate of your media file, in bits per second. This is derived from the file size and duration as (file size in bytes * 8) / duration in seconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BitRate")]
    public int? BitRate { get; init; }

    /// <summary>
    /// The total duration of your media file, in seconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Duration")]
    public double? Duration { get; init; }

    /// <summary>
    /// The format of your media file. For example: MP4, QuickTime (MOV), Matroska (MKV), WebM, MXF, Wave, AVI, MPEG-TS, MPEG-PS, MP3, FLAC, ASF (Windows Media / WMA), OGG, 3GP, 3G2, AAC (raw ADTS), AC-3, or Enhanced AC-3 (E-AC-3). Note that this will be blank if your media file has a format that the MediaConvert Probe operation does not recognize.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Format")]
    public FormatContainer? Format { get; init; }

    /// <summary>
    /// The start timecode of the media file, in HH:MM:SS:FF format (or HH:MM:SS;FF for drop frame timecode). Note that this field is null when the container does not include an embedded start timecode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTimecode")]
    public string? StartTimecode { get; init; }

    /// <summary>
    /// Details about each track (video, audio, or data) in the media file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tracks")]
    public IReadOnlyList<Track>? Tracks { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContainerAwsElementalMediaConvertOperationsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BitRate.ValueEquals(other.BitRate)
            && Duration.ValueEquals(other.Duration)
            && Format.ValueEquals(other.Format)
            && StartTimecode.ValueEquals(other.StartTimecode)
            && Tracks.ValueEquals(other.Tracks)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BitRate);
        hash.AddValue(Duration);
        hash.AddValue(Format);
        hash.AddValue(StartTimecode);
        hash.AddValue(Tracks);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
