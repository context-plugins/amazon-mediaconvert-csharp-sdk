using AmazonMediaconvert.Models;

namespace AmazonMediaconvert.Requests.Operations;

/// <summary>
/// The inputs of the CreateResourceShare operation.
/// </summary>
public sealed record CreateResourceShareRequest
{
    public ResourceShares2017829Request? Body { get; init; }
}
