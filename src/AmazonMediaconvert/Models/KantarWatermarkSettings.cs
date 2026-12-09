using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Models;

namespace AmazonMediaconvert.Models;

public record KantarWatermarkSettings
{
    /// <summary>
    /// Provide an audio channel name from your Kantar audio license.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChannelName")]
    public string? ChannelName { get; init; }

    /// <summary>
    /// Specify a unique identifier for Kantar to use for this piece of content.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContentReference")]
    public string? ContentReference { get; init; }

    /// <summary>
    /// Provide the name of the AWS Secrets Manager secret where your Kantar credentials are stored. Note that your MediaConvert service role must provide access to this secret. For more information, see https://docs.aws.amazon.com/mediaconvert/latest/ug/granting-permissions-for-mediaconvert-to-access-secrets-manager-secret.html. For instructions on creating a secret, see https://docs.aws.amazon.com/secretsmanager/latest/userguide/tutorials_basic.html, in the AWS Secrets Manager User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CredentialsSecretName")]
    public string? CredentialsSecretName { get; init; }

    /// <summary>
    /// Optional. Specify an offset, in whole seconds, from the start of your output and the beginning of the watermarking. When you don't specify an offset, Kantar defaults to zero.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FileOffset")]
    public double? FileOffset { get; init; }

    /// <summary>
    /// Provide your Kantar license ID number. You should get this number from Kantar.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KantarLicenseId")]
    public int? KantarLicenseId { get; init; }

    /// <summary>
    /// Provide the HTTPS endpoint to the Kantar server. You should get this endpoint from Kantar.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KantarServerUrl")]
    public string? KantarServerUrl { get; init; }

    /// <summary>
    /// Optional. Specify the Amazon S3 bucket where you want MediaConvert to store your Kantar watermark XML logs. When you don't specify a bucket, MediaConvert doesn't save these logs. Note that your MediaConvert service role must provide access to this location. For more information, see https://docs.aws.amazon.com/mediaconvert/latest/ug/iam-role.html
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogDestination")]
    public string? LogDestination { get; init; }

    /// <summary>
    /// You can optionally use this field to specify the first timestamp that Kantar embeds during watermarking. Kantar suggests that you be very cautious when using this Kantar feature, and that you use it only on channels that are managed specifically for use with this feature by your Audience Measurement Operator. For more information about this feature, contact Kantar technical support.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Metadata3")]
    public string? Metadata3 { get; init; }

    /// <summary>
    /// Additional metadata that MediaConvert sends to Kantar. Maximum length is 50 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Metadata4")]
    public string? Metadata4 { get; init; }

    /// <summary>
    /// Additional metadata that MediaConvert sends to Kantar. Maximum length is 50 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Metadata5")]
    public string? Metadata5 { get; init; }

    /// <summary>
    /// Additional metadata that MediaConvert sends to Kantar. Maximum length is 50 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Metadata6")]
    public string? Metadata6 { get; init; }

    /// <summary>
    /// Additional metadata that MediaConvert sends to Kantar. Maximum length is 50 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Metadata7")]
    public string? Metadata7 { get; init; }

    /// <summary>
    /// Additional metadata that MediaConvert sends to Kantar. Maximum length is 50 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Metadata8")]
    public string? Metadata8 { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
