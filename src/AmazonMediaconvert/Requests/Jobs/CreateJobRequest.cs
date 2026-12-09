using AmazonMediaconvert.Models;

namespace AmazonMediaconvert.Requests.Jobs;

/// <summary>
/// The inputs of the CreateJob operation.
/// </summary>
public sealed record CreateJobRequest
{
    public Jobs2017829Request? Body { get; init; }
}
