using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Models;

public record MsSmoothGroupSettings
{
    /// <summary>
    /// By default, the service creates one .ism Microsoft Smooth Streaming manifest for each Microsoft Smooth Streaming output group in your job. This default manifest references every output in the output group. To create additional manifests that reference a subset of the outputs in the output group, specify a list of them here.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalManifests")]
    public IReadOnlyList<MsSmoothAdditionalManifest>? AdditionalManifests { get; init; }

    /// <summary>
    /// COMBINE_DUPLICATE_STREAMS combines identical audio encoding settings across a Microsoft Smooth output group into a single audio stream.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AudioDeduplication")]
    public AudioDeduplication? AudioDeduplication { get; init; }

    /// <summary>
    /// Use Destination to specify the S3 output location and the output filename base. Destination accepts format identifiers. If you do not specify the base filename in the URI, the service will use the filename of the input file. If your job has multiple inputs, the service uses the filename of the first input file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Destination")]
    public string? Destination { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationSettings")]
    public DestinationSettings? DestinationSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Encryption")]
    public MsSmoothEncryptionSettings? Encryption { get; init; }

    /// <summary>
    /// Specify how you want MediaConvert to determine the fragment length. Choose Exact to have the encoder use the exact length that you specify with the setting Fragment length. This might result in extra I-frames. Choose Multiple of GOP to have the encoder round up the segment lengths to match the next GOP boundary.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FragmentLength")]
    public int? FragmentLength { get; init; }

    /// <summary>
    /// Specify how you want MediaConvert to determine the fragment length. Choose Exact to have the encoder use the exact length that you specify with the setting Fragment length. This might result in extra I-frames. Choose Multiple of GOP to have the encoder round up the segment lengths to match the next GOP boundary.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FragmentLengthControl")]
    public FragmentLengthControl? FragmentLengthControl { get; init; }

    /// <summary>
    /// Use Manifest encoding to specify the encoding format for the server and client manifest. Valid options are utf8 and utf16.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManifestEncoding")]
    public ManifestEncoding? ManifestEncoding { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MsSmoothGroupSettings? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AdditionalManifests.ValueEquals(other.AdditionalManifests)
            && AudioDeduplication.ValueEquals(other.AudioDeduplication)
            && Destination.ValueEquals(other.Destination)
            && DestinationSettings.ValueEquals(other.DestinationSettings)
            && Encryption.ValueEquals(other.Encryption)
            && FragmentLength.ValueEquals(other.FragmentLength)
            && FragmentLengthControl.ValueEquals(other.FragmentLengthControl)
            && ManifestEncoding.ValueEquals(other.ManifestEncoding)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AdditionalManifests);
        hash.AddValue(AudioDeduplication);
        hash.AddValue(Destination);
        hash.AddValue(DestinationSettings);
        hash.AddValue(Encryption);
        hash.AddValue(FragmentLength);
        hash.AddValue(FragmentLengthControl);
        hash.AddValue(ManifestEncoding);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
