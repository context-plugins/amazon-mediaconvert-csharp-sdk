using AmazonMediaconvert.Models;

namespace AmazonMediaconvert.Requests.Operations;

/// <summary>
/// The inputs of the Probe operation.
/// </summary>
public sealed record ProbeRequest
{
    public Probe2017829Request? Body { get; init; }
}
