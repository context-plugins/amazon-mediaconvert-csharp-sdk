namespace AmazonMediaconvert.Requests.Queues;

/// <summary>
/// The inputs of the DeleteQueue operation.
/// </summary>
public sealed record DeleteQueueRequest
{
    /// <summary>
    /// The name of the queue that you want to delete.
    /// </summary>
    public required string Name { get; init; }
}
