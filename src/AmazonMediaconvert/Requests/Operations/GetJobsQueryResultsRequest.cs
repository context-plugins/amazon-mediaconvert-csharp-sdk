namespace AmazonMediaconvert.Requests.Operations;

/// <summary>
/// The inputs of the GetJobsQueryResults operation.
/// </summary>
public sealed record GetJobsQueryResultsRequest
{
    /// <summary>
    /// The ID of the jobs query.
    /// </summary>
    public required string Id { get; init; }
}
