using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;

namespace AmazonMediaconvert.Models;

public record MsSmoothAdditionalManifest
{
    /// <summary>
    /// Specify a name modifier that the service adds to the name of this manifest to make it different from the file names of the other main manifests in the output group. For example, say that the default main manifest for your Microsoft Smooth group is film-name.ismv. If you enter "-no-premium" for this setting, then the file name the service generates for this top-level manifest is film-name-no-premium.ismv.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManifestNameModifier")]
    public string? ManifestNameModifier { get; init; }

    /// <summary>
    /// Specify the outputs that you want this additional top-level manifest to reference.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SelectedOutputs")]
    public IReadOnlyList<string>? SelectedOutputs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MsSmoothAdditionalManifest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ManifestNameModifier.ValueEquals(other.ManifestNameModifier)
            && SelectedOutputs.ValueEquals(other.SelectedOutputs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ManifestNameModifier);
        hash.AddValue(SelectedOutputs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
