namespace AmazonMediaconvert.Requests.Operations;

/// <summary>
/// The inputs of the ListVersions operation.
/// </summary>
public sealed record ListVersionsRequest
{
    /// <summary>
    /// Optional. Number of valid Job engine versions, up to twenty, that will be returned at one time.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Optional. Use this string, provided with the response to a previous request, to request the next batch of Job engine versions.
    /// </summary>
    public string? NextToken { get; init; }
}
