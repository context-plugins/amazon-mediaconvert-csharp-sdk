namespace AmazonMediaconvert.Requests.Jobs;

/// <summary>
/// The inputs of the GetJob operation.
/// </summary>
public sealed record GetJobRequest
{
    /// <summary>
    /// the job ID of the job.
    /// </summary>
    public required string Id { get; init; }
}
