using AmazonMediaconvert.Models;

namespace AmazonMediaconvert.Requests.Operations;

/// <summary>
/// The inputs of the StartJobsQuery operation.
/// </summary>
public sealed record StartJobsQueryRequest
{
    public JobsQueries2017829Request? Body { get; init; }
}
