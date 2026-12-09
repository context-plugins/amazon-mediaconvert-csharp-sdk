using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Indicates whether segments should be placed in subdirectories.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DirectoryStructure>))]
public sealed class DirectoryStructure : OpenStringEnum<DirectoryStructure>
{
    private DirectoryStructure(string value) : base(value)
    {
    }

    public static readonly DirectoryStructure SingleDirectory = new("SINGLE_DIRECTORY");

    public static readonly DirectoryStructure SubdirectoryPerStream = new("SUBDIRECTORY_PER_STREAM");

    public TResult Match<TResult>(Func<TResult> onSingleDirectory,
        Func<TResult> onSubdirectoryPerStream,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SingleDirectory => onSingleDirectory(),
            _ when this == SubdirectoryPerStream => onSubdirectoryPerStream(),
            _ => otherwise(Value)
        };

    public void Match(Action onSingleDirectory, Action onSubdirectoryPerStream, Action<string> otherwise)
    {
        if (this == SingleDirectory) onSingleDirectory();
        else if (this == SubdirectoryPerStream) onSubdirectoryPerStream();
        else otherwise(Value);
    }
}
