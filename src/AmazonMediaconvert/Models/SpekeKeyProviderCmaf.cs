using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;

namespace AmazonMediaconvert.Models;

public record SpekeKeyProviderCmaf
{
    /// <summary>
    /// If you want your key provider to encrypt the content keys that it provides to MediaConvert, set up a certificate with a master key using AWS Certificate Manager. Specify the certificate's Amazon Resource Name (ARN) here.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CertificateArn")]
    public string? CertificateArn { get; init; }

    /// <summary>
    /// Specify the DRM system IDs that you want signaled in the DASH manifest that MediaConvert creates as part of this CMAF package. The DASH manifest can currently signal up to three system IDs. For more information, see https://dashif.org/identifiers/content_protection/.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DashSignaledSystemIds")]
    public IReadOnlyList<string>? DashSignaledSystemIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionContractConfiguration")]
    public EncryptionContractConfiguration? EncryptionContractConfiguration { get; init; }

    /// <summary>
    /// Specify up to 3 DRM system IDs that you want signaled in the HLS manifest that MediaConvert creates as part of this CMAF package. For more information, see https://dashif.org/identifiers/content_protection/.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HlsSignaledSystemIds")]
    public IReadOnlyList<string>? HlsSignaledSystemIds { get; init; }

    /// <summary>
    /// Specify the resource ID that your SPEKE-compliant key provider uses to identify this content.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceId")]
    public string? ResourceId { get; init; }

    /// <summary>
    /// Specify the URL to the key server that your SPEKE-compliant DRM key provider uses to provide keys for encrypting your content.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Url")]
    public string? Url { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SpekeKeyProviderCmaf? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CertificateArn.ValueEquals(other.CertificateArn)
            && DashSignaledSystemIds.ValueEquals(other.DashSignaledSystemIds)
            && EncryptionContractConfiguration.ValueEquals(other.EncryptionContractConfiguration)
            && HlsSignaledSystemIds.ValueEquals(other.HlsSignaledSystemIds)
            && ResourceId.ValueEquals(other.ResourceId)
            && Url.ValueEquals(other.Url)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CertificateArn);
        hash.AddValue(DashSignaledSystemIds);
        hash.AddValue(EncryptionContractConfiguration);
        hash.AddValue(HlsSignaledSystemIds);
        hash.AddValue(ResourceId);
        hash.AddValue(Url);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
