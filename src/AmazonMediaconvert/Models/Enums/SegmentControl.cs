using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// When set to SINGLE_FILE, a single output file is generated, which is internally segmented using the Fragment Length and Segment Length. When set to SEGMENTED_FILES, separate segment files will be created.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SegmentControl>))]
public sealed class SegmentControl : OpenStringEnum<SegmentControl>
{
    private SegmentControl(string value) : base(value)
    {
    }

    public static readonly SegmentControl SingleFile = new("SINGLE_FILE");

    public static readonly SegmentControl SegmentedFiles = new("SEGMENTED_FILES");

    public TResult Match<TResult>(Func<TResult> onSingleFile,
        Func<TResult> onSegmentedFiles,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SingleFile => onSingleFile(),
            _ when this == SegmentedFiles => onSegmentedFiles(),
            _ => otherwise(Value)
        };

    public void Match(Action onSingleFile, Action onSegmentedFiles, Action<string> otherwise)
    {
        if (this == SingleFile) onSingleFile();
        else if (this == SegmentedFiles) onSegmentedFiles();
        else otherwise(Value);
    }
}
