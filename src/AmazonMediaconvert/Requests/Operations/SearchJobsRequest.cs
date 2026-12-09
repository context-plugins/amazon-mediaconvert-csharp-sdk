using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Requests.Operations;

/// <summary>
/// The inputs of the SearchJobs operation.
/// </summary>
public sealed record SearchJobsRequest
{
    /// <summary>
    /// Optional. Provide your input file URL or your partial input file name. The maximum length for an input file is 300 characters.
    /// </summary>
    public string? InputFile { get; init; }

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
    public OrderSearchJobs? Order { get; init; }

    /// <summary>
    /// Optional. Provide a queue name, or a queue ARN, to return only jobs from that queue.
    /// </summary>
    public string? Queue { get; init; }

    /// <summary>
    /// Optional. A job's status can be SUBMITTED, PROGRESSING, COMPLETE, CANCELED, or ERROR.
    /// </summary>
    public StatusSearchJobs? Status { get; init; }
}
