using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Models;

namespace AmazonMediaconvert.Models;

public record Metadata
{
    /// <summary>
    /// The entity tag (ETag) of the file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ETag")]
    public string? ETag { get; init; }

    /// <summary>
    /// The size of the media file, in bytes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FileSize")]
    public int? FileSize { get; init; }

    /// <summary>
    /// The last modification timestamp of the media file, in Unix time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModified")]
    public DateTimeOffset? LastModified { get; init; }

    /// <summary>
    /// The MIME type of the media file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MimeType")]
    public string? MimeType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
