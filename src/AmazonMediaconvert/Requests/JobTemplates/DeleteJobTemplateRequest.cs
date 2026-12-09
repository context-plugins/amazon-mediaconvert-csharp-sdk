namespace AmazonMediaconvert.Requests.JobTemplates;

/// <summary>
/// The inputs of the DeleteJobTemplate operation.
/// </summary>
public sealed record DeleteJobTemplateRequest
{
    /// <summary>
    /// The name of the job template to be deleted.
    /// </summary>
    public required string Name { get; init; }
}
