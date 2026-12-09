using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Models;

public record VideoOverlayInput
{
    /// <summary>
    /// Use Audio selectors to specify audio to use during your Video overlay. You can use multiple Audio selectors per Video overlay. When you include an Audio selector within a Video overlay, MediaConvert mutes any Audio selectors with the same name from the underlying input. For example, if your underlying input has Audio selector 1 and Audio selector 2, and your Video overlay only has Audio selector 1, then MediaConvert replaces all audio for Audio selector 1 during the Video overlay. To replace all audio for all Audio selectors from the underlying input by using a single Audio selector in your ov
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AudioSelectors")]
    public IReadOnlyDictionary<string, AudioSelector>? AudioSelectors
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Specify the input file S3, HTTP, or HTTPS URL for your video overlay. To specify one or more Transitions for your base input video instead: Leave blank.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FileInput")]
    public string? FileInput { get; init; }

    /// <summary>
    /// Specify one or more clips to use from your video overlay. When you include an input clip, you must also specify its start timecode, end timecode, or both start and end timecode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InputClippings")]
    public IReadOnlyList<VideoOverlayInputClipping>? InputClippings { get; init; }

    /// <summary>
    /// Specify the timecode source for your video overlay input clips. To use the timecode present in your video overlay: Choose Embedded. To use a zerobased timecode: Choose Start at 0. To choose a timecode: Choose Specified start. When you do, enter the starting timecode in Start timecode. If you don't specify a value for Timecode source, MediaConvert uses Embedded by default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimecodeSource")]
    public TimecodeSourceVideoOverlayInput? TimecodeSource { get; init; }

    /// <summary>
    /// Specify the starting timecode for this video overlay. To use this setting, you must set Timecode source to Specified start.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimecodeStart")]
    public string? TimecodeStart { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VideoOverlayInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AudioSelectors.ValueEquals(other.AudioSelectors)
            && FileInput.ValueEquals(other.FileInput)
            && InputClippings.ValueEquals(other.InputClippings)
            && TimecodeSource.ValueEquals(other.TimecodeSource)
            && TimecodeStart.ValueEquals(other.TimecodeStart)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AudioSelectors);
        hash.AddValue(FileInput);
        hash.AddValue(InputClippings);
        hash.AddValue(TimecodeSource);
        hash.AddValue(TimecodeStart);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
