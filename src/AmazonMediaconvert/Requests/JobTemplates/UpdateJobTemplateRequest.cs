using AmazonMediaconvert.Models;

namespace AmazonMediaconvert.Requests.JobTemplates;

/// <summary>
/// The inputs of the UpdateJobTemplate operation.
/// </summary>
public sealed record UpdateJobTemplateRequest
{
    /// <summary>
    /// The name of the job template you are modifying
    /// </summary>
    public required string Name { get; init; }

    public JobTemplates2017829RequestUpdateJobTemplate? Body { get; init; }
}
