using AmazonMediaconvert.Models;

namespace AmazonMediaconvert.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource that you want to remove tags from. To get the ARN, send a GET request with the resource name.
    /// </summary>
    public required string Arn { get; init; }

    public Tags2017829Request? Body { get; init; }
}
