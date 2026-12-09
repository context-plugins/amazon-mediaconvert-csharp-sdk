using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;

namespace AmazonMediaconvert.Models;

public record OutputGroup
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutomatedEncodingSettings")]
    public AutomatedEncodingSettings? AutomatedEncodingSettings { get; init; }

    /// <summary>
    /// Use Custom Group Name to specify a name for the output group. This value is displayed on the console and can make your job settings JSON more human-readable. It does not affect your outputs. Use up to twelve characters that are either letters, numbers, spaces, or underscores.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomName")]
    public string? CustomName { get; init; }

    /// <summary>
    /// Name of the output group
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutputGroupSettings")]
    public OutputGroupSettings? OutputGroupSettings { get; init; }

    /// <summary>
    /// This object holds groups of encoding settings, one group of settings per output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Outputs")]
    public IReadOnlyList<Output>? Outputs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OutputGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AutomatedEncodingSettings.ValueEquals(other.AutomatedEncodingSettings)
            && CustomName.ValueEquals(other.CustomName)
            && Name.ValueEquals(other.Name)
            && OutputGroupSettings.ValueEquals(other.OutputGroupSettings)
            && Outputs.ValueEquals(other.Outputs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AutomatedEncodingSettings);
        hash.AddValue(CustomName);
        hash.AddValue(Name);
        hash.AddValue(OutputGroupSettings);
        hash.AddValue(Outputs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
