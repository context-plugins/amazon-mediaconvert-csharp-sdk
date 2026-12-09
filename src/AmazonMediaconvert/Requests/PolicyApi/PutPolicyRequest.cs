using AmazonMediaconvert.Models;

namespace AmazonMediaconvert.Requests.PolicyApi;

/// <summary>
/// The inputs of the PutPolicy operation.
/// </summary>
public sealed record PutPolicyRequest
{
    public Policy2017829Request? Body { get; init; }
}
