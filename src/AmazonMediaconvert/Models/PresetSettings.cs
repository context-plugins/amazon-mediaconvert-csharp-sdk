using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;

namespace AmazonMediaconvert.Models;

public record PresetSettings
{
    /// <summary>
    /// Contains groups of audio encoding settings organized by audio codec. Include one instance of per output. Can contain multiple groups of encoding settings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AudioDescriptions")]
    public IReadOnlyList<AudioDescription>? AudioDescriptions { get; init; }

    /// <summary>
    /// This object holds groups of settings related to captions for one output. For each output that has captions, include one instance of CaptionDescriptions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CaptionDescriptions")]
    public IReadOnlyList<CaptionDescriptionPreset>? CaptionDescriptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContainerSettings")]
    public ContainerSettings? ContainerSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VideoDescription")]
    public VideoDescription? VideoDescription { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PresetSettings? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AudioDescriptions.ValueEquals(other.AudioDescriptions)
            && CaptionDescriptions.ValueEquals(other.CaptionDescriptions)
            && ContainerSettings.ValueEquals(other.ContainerSettings)
            && VideoDescription.ValueEquals(other.VideoDescription)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AudioDescriptions);
        hash.AddValue(CaptionDescriptions);
        hash.AddValue(ContainerSettings);
        hash.AddValue(VideoDescription);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
