using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Models;

namespace AmazonMediaconvert.Models;

public record DvbNitSettings
{
    /// <summary>
    /// The numeric value placed in the Network Information Table (NIT).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkId")]
    public int? NetworkId { get; init; }

    /// <summary>
    /// The network name text placed in the network_name_descriptor inside the Network Information Table. Maximum length is 256 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkName")]
    public string? NetworkName { get; init; }

    /// <summary>
    /// The number of milliseconds between instances of this table in the output transport stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NitInterval")]
    public int? NitInterval { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
