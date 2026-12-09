using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;

namespace AmazonMediaconvert.Models;

public record Output
{
    /// <summary>
    /// Contains groups of audio encoding settings organized by audio codec. Include one instance of per output. Can contain multiple groups of encoding settings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AudioDescriptions")]
    public IReadOnlyList<AudioDescription>? AudioDescriptions { get; init; }

    /// <summary>
    /// Contains groups of captions settings. For each output that has captions, include one instance of CaptionDescriptions. Can contain multiple groups of captions settings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CaptionDescriptions")]
    public IReadOnlyList<CaptionDescription>? CaptionDescriptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContainerSettings")]
    public ContainerSettings? ContainerSettings { get; init; }

    /// <summary>
    /// Use Extension to specify the file extension for outputs in File output groups. If you do not specify a value, the service will use default extensions by container type as follows * MPEG-2 transport stream, m2ts * Quicktime, mov * MXF container, mxf * MPEG-4 container, mp4 * WebM container, webm * Animated GIF container, gif * No Container, the service will use codec extensions (e.g. AAC, H265, H265, AC3)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Extension")]
    public string? Extension { get; init; }

    /// <summary>
    /// Use Name modifier to have the service add a string to the end of each output filename. You specify the base filename as part of your destination URI. When you create multiple outputs in the same output group, Name modifier is required. Name modifier also accepts format identifiers. For DASH ISO outputs, if you use the format identifiers $Number$ or $Time$ in one output, you must use them in the same way in all outputs of the output group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NameModifier")]
    public string? NameModifier { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutputSettings")]
    public OutputSettings? OutputSettings { get; init; }

    /// <summary>
    /// Use Preset to specify a preset for your transcoding settings. Provide the system or custom preset name. You can specify either Preset or Container settings, but not both.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Preset")]
    public string? Preset { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VideoDescription")]
    public VideoDescription? VideoDescription { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Output? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AudioDescriptions.ValueEquals(other.AudioDescriptions)
            && CaptionDescriptions.ValueEquals(other.CaptionDescriptions)
            && ContainerSettings.ValueEquals(other.ContainerSettings)
            && Extension.ValueEquals(other.Extension)
            && NameModifier.ValueEquals(other.NameModifier)
            && OutputSettings.ValueEquals(other.OutputSettings)
            && Preset.ValueEquals(other.Preset)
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
        hash.AddValue(Extension);
        hash.AddValue(NameModifier);
        hash.AddValue(OutputSettings);
        hash.AddValue(Preset);
        hash.AddValue(VideoDescription);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
