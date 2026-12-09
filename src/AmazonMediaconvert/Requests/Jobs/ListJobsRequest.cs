using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Requests.Jobs;

/// <summary>
/// The inputs of the ListJobs operation.
/// </summary>
public sealed record ListJobsRequest
{
    /// <summary>
    /// Optional. Number of jobs, up to twenty, that will be returned at one time.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Optional. Use this string, provided with the response to a previous request, to request the next batch of jobs.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// Optional. When you request lists of resources, you can specify whether they are sorted in ASCENDING or DESCENDING order. Default varies by resource.
    /// </summary>
    public Order? Order { get; init; }

    /// <summary>
    /// Optional. Provide a queue name to get back only jobs from that queue.
    /// </summary>
    public string? Queue { get; init; }

    /// <summary>
    /// Optional. A job's status can be SUBMITTED, PROGRESSING, COMPLETE, CANCELED, or ERROR.
    /// </summary>
    public StatusListJobs? Status { get; init; }
}
