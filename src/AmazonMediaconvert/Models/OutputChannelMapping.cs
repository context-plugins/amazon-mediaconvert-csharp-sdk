using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;

namespace AmazonMediaconvert.Models;

public record OutputChannelMapping
{
    /// <summary>
    /// Use this setting to specify your remix values when they are integers, such as -10, 0, or 4.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InputChannels")]
    public IReadOnlyList<int>? InputChannels { get; init; }

    /// <summary>
    /// Use this setting to specify your remix values when they have a decimal component, such as -10.312, 0.08, or 4.9. MediaConvert rounds your remixing values to the nearest thousandth.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InputChannelsFineTune")]
    public IReadOnlyList<double>? InputChannelsFineTune { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OutputChannelMapping? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InputChannels.ValueEquals(other.InputChannels)
            && InputChannelsFineTune.ValueEquals(other.InputChannelsFineTune)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InputChannels);
        hash.AddValue(InputChannelsFineTune);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
