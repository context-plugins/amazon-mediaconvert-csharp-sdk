using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Models;

public record VideoOverlay
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Crop")]
    public VideoOverlayCrop? Crop { get; init; }

    /// <summary>
    /// Enter the end timecode in the base input video for this overlay. Your overlay will be active through this frame. To display your video overlay for the duration of the base input video: Leave blank. Use the format HH:MM:SS:FF or HH:MM:SS;FF, where HH is the hour, MM is the minute, SS isthe second, and FF is the frame number. When entering this value, take into account your choice for the base input video's timecode source. For example, if you have embedded timecodes that start at 01:00:00:00 and you want your overlay to end ten minutes into the video, enter 01:10:00:00.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndTimecode")]
    public string? EndTimecode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InitialPosition")]
    public VideoOverlayPosition? InitialPosition { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Input")]
    public VideoOverlayInput? Input { get; init; }

    /// <summary>
    /// Specify whether your video overlay repeats or plays only once. To repeat your video overlay on a loop: Keep the default value, Repeat. Your overlay will repeat for the duration of the base input video. To playback your video overlay only once: Choose Once. With either option, you can end playback at a time that you specify by entering a value for End timecode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Playback")]
    public Playback? Playback { get; init; }

    /// <summary>
    /// Enter the start timecode in the base input video for this overlay. Your overlay will be active starting with this frame. To display your video overlay starting at the beginning of the base input video: Leave blank. Use the format HH:MM:SS:FF or HH:MM:SS;FF, where HH is the hour, MM is the minute, SS is the second, and FF is the frame number. When entering this value, take into account your choice for the base input video's timecode source. For example, if you have embedded timecodes that start at 01:00:00:00 and you want your overlay to begin five minutes into the video, enter 01:05:00:00.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTimecode")]
    public string? StartTimecode { get; init; }

    /// <summary>
    /// Specify one or more transitions for your video overlay. Use Transitions to reposition or resize your overlay over time. To use the same position and size for the duration of your video overlay: Leave blank. To specify a Transition: Enter a value for Start timecode, End Timecode, X Position, Y Position, Width, or Height.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Transitions")]
    public IReadOnlyList<VideoOverlayTransition>? Transitions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VideoOverlay? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Crop.ValueEquals(other.Crop)
            && EndTimecode.ValueEquals(other.EndTimecode)
            && InitialPosition.ValueEquals(other.InitialPosition)
            && Input.ValueEquals(other.Input)
            && Playback.ValueEquals(other.Playback)
            && StartTimecode.ValueEquals(other.StartTimecode)
            && Transitions.ValueEquals(other.Transitions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Crop);
        hash.AddValue(EndTimecode);
        hash.AddValue(InitialPosition);
        hash.AddValue(Input);
        hash.AddValue(Playback);
        hash.AddValue(StartTimecode);
        hash.AddValue(Transitions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
