using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Requests.Queues;

/// <summary>
/// The inputs of the ListQueues operation.
/// </summary>
public sealed record ListQueuesRequest
{
    /// <summary>
    /// Optional. When you request a list of queues, you can choose to list them alphabetically by NAME or chronologically by CREATION_DATE. If you don't specify, the service will list them by creation date.
    /// </summary>
    public ListByAwsElementalMediaConvertQueuesApi? ListBy { get; init; }

    /// <summary>
    /// Optional. Number of queues, up to twenty, that will be returned at one time.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Use this string, provided with the response to a previous request, to request the next batch of queues.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// Optional. When you request lists of resources, you can specify whether they are sorted in ASCENDING or DESCENDING order. Default varies by resource.
    /// </summary>
    public Order? Order { get; init; }
}
