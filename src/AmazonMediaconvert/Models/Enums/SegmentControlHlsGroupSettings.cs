using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// When set to SINGLE_FILE, emits program as a single media resource (.ts) file, uses #EXT-X-BYTERANGE tags to index segment for playback.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SegmentControlHlsGroupSettings>))]
public sealed class SegmentControlHlsGroupSettings : OpenStringEnum<SegmentControlHlsGroupSettings>
{
    private SegmentControlHlsGroupSettings(string value) : base(value)
    {
    }

    public static readonly SegmentControlHlsGroupSettings SingleFile = new("SINGLE_FILE");

    public static readonly SegmentControlHlsGroupSettings SegmentedFiles = new("SEGMENTED_FILES");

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
