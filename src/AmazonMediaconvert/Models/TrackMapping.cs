using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;

namespace AmazonMediaconvert.Models;

public record TrackMapping
{
    /// <summary>
    /// The index numbers of the audio tracks in your media file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AudioTrackIndexes")]
    public IReadOnlyList<int>? AudioTrackIndexes { get; init; }

    /// <summary>
    /// The index numbers of the data tracks in your media file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataTrackIndexes")]
    public IReadOnlyList<int>? DataTrackIndexes { get; init; }

    /// <summary>
    /// The index numbers of the video tracks in your media file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VideoTrackIndexes")]
    public IReadOnlyList<int>? VideoTrackIndexes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TrackMapping? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AudioTrackIndexes.ValueEquals(other.AudioTrackIndexes)
            && DataTrackIndexes.ValueEquals(other.DataTrackIndexes)
            && VideoTrackIndexes.ValueEquals(other.VideoTrackIndexes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AudioTrackIndexes);
        hash.AddValue(DataTrackIndexes);
        hash.AddValue(VideoTrackIndexes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
