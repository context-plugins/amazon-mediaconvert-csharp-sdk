using AmazonMediaconvert.Models;

namespace AmazonMediaconvert.Requests.Certificates;

/// <summary>
/// The inputs of the AssociateCertificate operation.
/// </summary>
public sealed record AssociateCertificateRequest
{
    public Certificates2017829Request? Body { get; init; }
}
