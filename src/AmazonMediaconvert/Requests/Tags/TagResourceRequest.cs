using AmazonMediaconvert.Models;

namespace AmazonMediaconvert.Requests.Tags;

/// <summary>
/// The inputs of the TagResource operation.
/// </summary>
public sealed record TagResourceRequest
{
    public Tags2017829RequestTagResource? Body { get; init; }
}
