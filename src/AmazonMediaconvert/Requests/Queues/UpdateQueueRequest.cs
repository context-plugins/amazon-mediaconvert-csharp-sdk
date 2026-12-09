using AmazonMediaconvert.Models;

namespace AmazonMediaconvert.Requests.Queues;

/// <summary>
/// The inputs of the UpdateQueue operation.
/// </summary>
public sealed record UpdateQueueRequest
{
    /// <summary>
    /// The name of the queue that you are modifying.
    /// </summary>
    public required string Name { get; init; }

    public Queues2017829RequestUpdateQueue? Body { get; init; }
}
