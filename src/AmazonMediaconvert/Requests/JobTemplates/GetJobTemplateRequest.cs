namespace AmazonMediaconvert.Requests.JobTemplates;

/// <summary>
/// The inputs of the GetJobTemplate operation.
/// </summary>
public sealed record GetJobTemplateRequest
{
    /// <summary>
    /// The name of the job template.
    /// </summary>
    public required string Name { get; init; }
}
