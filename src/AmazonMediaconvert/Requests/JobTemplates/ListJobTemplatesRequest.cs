using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Requests.JobTemplates;

/// <summary>
/// The inputs of the ListJobTemplates operation.
/// </summary>
public sealed record ListJobTemplatesRequest
{
    /// <summary>
    /// Optionally, specify a job template category to limit responses to only job templates from that category.
    /// </summary>
    public string? Category { get; init; }

    /// <summary>
    /// Optional. When you request a list of job templates, you can choose to list them alphabetically by NAME or chronologically by CREATION_DATE. If you don't specify, the service will list them by name.
    /// </summary>
    public ListBy? ListBy { get; init; }

    /// <summary>
    /// Optional. Number of job templates, up to twenty, that will be returned at one time.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Use this string, provided with the response to a previous request, to request the next batch of job templates.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// Optional. When you request lists of resources, you can specify whether they are sorted in ASCENDING or DESCENDING order. Default varies by resource.
    /// </summary>
    public Order? Order { get; init; }
}
