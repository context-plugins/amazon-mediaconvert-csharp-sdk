namespace AmazonMediaconvert.Requests.Jobs;

/// <summary>
/// The inputs of the CancelJob operation.
/// </summary>
public sealed record CancelJobRequest
{
    /// <summary>
    /// The Job ID of the job to be cancelled.
    /// </summary>
    public required string Id { get; init; }
}
