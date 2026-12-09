using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Models;

public record AudioSelector
{
    /// <summary>
    /// Apply audio timing corrections to help synchronize audio and video in your output. To apply timing corrections, your input must meet the following requirements: * Container: MP4, or MOV, with an accurate time-to-sample (STTS) table. * Audio track: AAC. Choose from the following audio timing correction settings: * Disabled (Default): Apply no correction. * Auto: Recommended for most inputs. MediaConvert analyzes the audio timing in your input and determines which correction setting to use, if needed. * Track: Adjust the duration of each audio frame by a constant amount to align the audio track
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AudioDurationCorrection")]
    public AudioDurationCorrection? AudioDurationCorrection { get; init; }

    /// <summary>
    /// Selects a specific language code from within an audio source, using the ISO 639-2 or ISO 639-3 three-letter language code
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomLanguageCode")]
    public string? CustomLanguageCode { get; init; }

    /// <summary>
    /// Specify a fallback audio selector for this input. Use to ensure outputs have audio even when the audio selector you specify in your output is missing from the source. DEFAULT (Checked in the MediaConvert console): If your output settings specify an audio selector that does not exist in this input, MediaConvert uses this audio selector instead. This is useful when you have multiple inputs with a different number of audio tracks. NOT_DEFAULT (Unchecked in the MediaConvert console): MediaConvert will not fallback from any missing audio selector. Any output specifying a missing audio selector will
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultSelection")]
    public DefaultSelection? DefaultSelection { get; init; }

    /// <summary>
    /// Specify the S3, HTTP, or HTTPS URL for your external audio file input.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExternalAudioFileInput")]
    public string? ExternalAudioFileInput { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HlsRenditionGroupSettings")]
    public HlsRenditionGroupSettings? HlsRenditionGroupSettings { get; init; }

    /// <summary>
    /// Specify the language, using an ISO 639-2 three-letter code in all capital letters. You can find a list of codes at: https://www.loc.gov/standards/iso639-2/php/code_list.php
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LanguageCode")]
    public LanguageCodeVariantShtxjh? LanguageCode { get; init; }

    /// <summary>
    /// Specify a time delta, in milliseconds, to offset the audio from the input video. To specify no offset: Keep the default value, 0. To specify an offset: Enter an integer from -2147483648 to 2147483647
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Offset")]
    public int? Offset { get; init; }

    /// <summary>
    /// Selects a specific PID from within an audio source (e.g. 257 selects PID 0x101).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Pids")]
    public IReadOnlyList<int>? Pids { get; init; }

    /// <summary>
    /// Use this setting for input streams that contain Dolby E, to have the service extract specific program data from the track. To select multiple programs, create multiple selectors with the same Track and different Program numbers. In the console, this setting is visible when you set Selector type to Track. Choose the program number from the dropdown list. If your input file has incorrect metadata, you can choose All channels instead of a program number to have the service ignore the program IDs and include all the programs in the track.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProgramSelection")]
    public int? ProgramSelection { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemixSettings")]
    public RemixSettings? RemixSettings { get; init; }

    /// <summary>
    /// Specify how MediaConvert selects audio content within your input. The default is Track. PID: Select audio by specifying the Packet Identifier (PID) values for MPEG Transport Stream inputs. Use this when you know the exact PID values of your audio streams. Track: Default. Select audio by track number. This is the most common option and works with most input container formats. If more types of audio data get recognized in the future, these numberings may shift, but the numberings used for Stream mode will not. Language code: Select audio by language using an ISO 639-2 or ISO 639-3 three-letter c
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SelectorType")]
    public SelectorType? SelectorType { get; init; }

    /// <summary>
    /// Specify whether to pass SMPTE 337M-wrapped audio (such as Dolby E) through without unwrapping. Choose Enabled to pass the SMPTE 337M container through unchanged, treating the track as raw PCM. Choose Disabled (default) to automatically detect and unwrap SMPTE 337M data, extracting the underlying Dolby E programs as separate audio tracks for encoding. When this field is absent, the service defaults to Disabled (auto-unwrap).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Smpte337Passthrough")]
    public Smpte337Passthrough? Smpte337Passthrough { get; init; }

    /// <summary>
    /// Identify a track from the input audio to include in this selector by entering the stream index number. These numberings count all tracks in the input file, but only a track containing audio data may be used here. To include several tracks in a single audio selector, specify multiple tracks as follows. Using the console, enter a comma-separated list. For example, type "1,2,3" to include tracks 1 through 3.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Streams")]
    public IReadOnlyList<int>? Streams { get; init; }

    /// <summary>
    /// Identify a track from the input audio to include in this selector by entering the track index number. These numberings include only tracks recognized as audio. If the service recognizes more types of audio tracks in the future, these numberings may shift. To include several tracks in a single audio selector, specify multiple tracks as follows. Using the console, enter a comma-separated list. For example, type "1,2,3" to include tracks 1 through 3.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tracks")]
    public IReadOnlyList<int>? Tracks { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AudioSelector? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AudioDurationCorrection.ValueEquals(other.AudioDurationCorrection)
            && CustomLanguageCode.ValueEquals(other.CustomLanguageCode)
            && DefaultSelection.ValueEquals(other.DefaultSelection)
            && ExternalAudioFileInput.ValueEquals(other.ExternalAudioFileInput)
            && HlsRenditionGroupSettings.ValueEquals(other.HlsRenditionGroupSettings)
            && LanguageCode.ValueEquals(other.LanguageCode)
            && Offset.ValueEquals(other.Offset)
            && Pids.ValueEquals(other.Pids)
            && ProgramSelection.ValueEquals(other.ProgramSelection)
            && RemixSettings.ValueEquals(other.RemixSettings)
            && SelectorType.ValueEquals(other.SelectorType)
            && Smpte337Passthrough.ValueEquals(other.Smpte337Passthrough)
            && Streams.ValueEquals(other.Streams)
            && Tracks.ValueEquals(other.Tracks)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AudioDurationCorrection);
        hash.AddValue(CustomLanguageCode);
        hash.AddValue(DefaultSelection);
        hash.AddValue(ExternalAudioFileInput);
        hash.AddValue(HlsRenditionGroupSettings);
        hash.AddValue(LanguageCode);
        hash.AddValue(Offset);
        hash.AddValue(Pids);
        hash.AddValue(ProgramSelection);
        hash.AddValue(RemixSettings);
        hash.AddValue(SelectorType);
        hash.AddValue(Smpte337Passthrough);
        hash.AddValue(Streams);
        hash.AddValue(Tracks);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
