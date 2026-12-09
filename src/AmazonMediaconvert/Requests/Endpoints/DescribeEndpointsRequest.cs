using AmazonMediaconvert.Models;

namespace AmazonMediaconvert.Requests.Endpoints;

/// <summary>
/// The inputs of the DescribeEndpoints operation.
/// </summary>
public sealed record DescribeEndpointsRequest
{
    public Endpoints2017829Request? Body { get; init; }
}
