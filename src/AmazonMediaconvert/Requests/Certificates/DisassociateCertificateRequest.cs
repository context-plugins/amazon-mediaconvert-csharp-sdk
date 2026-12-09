namespace AmazonMediaconvert.Requests.Certificates;

/// <summary>
/// The inputs of the DisassociateCertificate operation.
/// </summary>
public sealed record DisassociateCertificateRequest
{
    /// <summary>
    /// The ARN of the ACM certificate that you want to disassociate from your MediaConvert resource.
    /// </summary>
    public required string Arn { get; init; }
}
