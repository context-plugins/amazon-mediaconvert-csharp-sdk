using AmazonMediaconvert.Models;

namespace AmazonMediaconvert.Requests.Queues;

/// <summary>
/// The inputs of the CreateQueue operation.
/// </summary>
public sealed record CreateQueueRequest
{
    public Queues2017829Request? Body { get; init; }
}
