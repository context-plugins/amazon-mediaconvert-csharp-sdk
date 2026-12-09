using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Models;

public record EmbeddedSourceSettings
{
    /// <summary>
    /// Specify whether this set of input captions appears in your outputs in both 608 and 708 format. If you choose Upconvert, MediaConvert includes the captions data in two ways: it passes the 608 data through using the 608 compatibility bytes fields of the 708 wrapper, and it also translates the 608 data into 708.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Convert608To708")]
    public Convert608To708? Convert608To708 { get; init; }

    /// <summary>
    /// Specifies the 608/708 channel number within the video track from which to extract captions. Unused for passthrough.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Source608ChannelNumber")]
    public int? Source608ChannelNumber { get; init; }

    /// <summary>
    /// Specifies the video track index used for extracting captions. The system only supports one input video track, so this should always be set to '1'.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Source608TrackNumber")]
    public int? Source608TrackNumber { get; init; }

    /// <summary>
    /// By default, the service terminates any unterminated captions at the end of each input. If you want the caption to continue onto your next input, disable this setting.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TerminateCaptions")]
    public TerminateCaptions? TerminateCaptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
