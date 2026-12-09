using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// COMBINE_DUPLICATE_STREAMS combines identical audio encoding settings across a Microsoft Smooth output group into a single audio stream.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AudioDeduplication>))]
public sealed class AudioDeduplication : OpenStringEnum<AudioDeduplication>
{
    private AudioDeduplication(string value) : base(value)
    {
    }

    public static readonly AudioDeduplication CombineDuplicateStreams = new("COMBINE_DUPLICATE_STREAMS");

    public static readonly AudioDeduplication None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onCombineDuplicateStreams,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CombineDuplicateStreams => onCombineDuplicateStreams(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onCombineDuplicateStreams, Action onNone, Action<string> otherwise)
    {
        if (this == CombineDuplicateStreams) onCombineDuplicateStreams();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
