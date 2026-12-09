using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;

namespace AmazonMediaconvert.Models;

public record SpekeKeyProvider
{
    /// <summary>
    /// If you want your key provider to encrypt the content keys that it provides to MediaConvert, set up a certificate with a master key using AWS Certificate Manager. Specify the certificate's Amazon Resource Name (ARN) here.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CertificateArn")]
    public string? CertificateArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionContractConfiguration")]
    public EncryptionContractConfiguration? EncryptionContractConfiguration { get; init; }

    /// <summary>
    /// Specify the resource ID that your SPEKE-compliant key provider uses to identify this content.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceId")]
    public string? ResourceId { get; init; }

    /// <summary>
    /// Relates to SPEKE implementation. DRM system identifiers. DASH output groups support a max of two system ids. HLS output groups support a max of 3 system ids. Other group types support one system id. See https://dashif.org/identifiers/content_protection/ for more details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SystemIds")]
    public IReadOnlyList<string>? SystemIds { get; init; }

    /// <summary>
    /// Specify the URL to the key server that your SPEKE-compliant DRM key provider uses to provide keys for encrypting your content.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Url")]
    public string? Url { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SpekeKeyProvider? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CertificateArn.ValueEquals(other.CertificateArn)
            && EncryptionContractConfiguration.ValueEquals(other.EncryptionContractConfiguration)
            && ResourceId.ValueEquals(other.ResourceId)
            && SystemIds.ValueEquals(other.SystemIds)
            && Url.ValueEquals(other.Url)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CertificateArn);
        hash.AddValue(EncryptionContractConfiguration);
        hash.AddValue(ResourceId);
        hash.AddValue(SystemIds);
        hash.AddValue(Url);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
