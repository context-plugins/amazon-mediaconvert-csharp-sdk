using AmazonMediaconvert.Models;

namespace AmazonMediaconvert.Requests.JobTemplates;

/// <summary>
/// The inputs of the CreateJobTemplate operation.
/// </summary>
public sealed record CreateJobTemplateRequest
{
    public JobTemplates2017829Request? Body { get; init; }
}
