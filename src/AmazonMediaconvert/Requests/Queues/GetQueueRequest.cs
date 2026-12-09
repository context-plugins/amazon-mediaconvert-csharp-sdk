namespace AmazonMediaconvert.Requests.Queues;

/// <summary>
/// The inputs of the GetQueue operation.
/// </summary>
public sealed record GetQueueRequest
{
    /// <summary>
    /// The name of the queue that you want information about.
    /// </summary>
    public required string Name { get; init; }
}
