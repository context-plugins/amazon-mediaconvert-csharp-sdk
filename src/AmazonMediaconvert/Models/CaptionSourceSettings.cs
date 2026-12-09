using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Models;

public record CaptionSourceSettings
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AncillarySourceSettings")]
    public AncillarySourceSettings? AncillarySourceSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DvbSubSourceSettings")]
    public DvbSubSourceSettings? DvbSubSourceSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmbeddedSourceSettings")]
    public EmbeddedSourceSettings? EmbeddedSourceSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FileSourceSettings")]
    public FileSourceSettings? FileSourceSettings { get; init; }

    /// <summary>
    /// Use Source to identify the format of your input captions. The service cannot auto-detect caption format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceType")]
    public SourceType? SourceType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeletextSourceSettings")]
    public TeletextSourceSettings? TeletextSourceSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrackSourceSettings")]
    public TrackSourceSettings? TrackSourceSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WebvttHlsSourceSettings")]
    public WebvttHlsSourceSettings? WebvttHlsSourceSettings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
