using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// A job's phase can be PROBING, TRANSCODING OR UPLOADING
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CurrentPhase>))]
public sealed class CurrentPhase : OpenStringEnum<CurrentPhase>
{
    private CurrentPhase(string value) : base(value)
    {
    }

    public static readonly CurrentPhase Probing = new("PROBING");

    public static readonly CurrentPhase Transcoding = new("TRANSCODING");

    public static readonly CurrentPhase Uploading = new("UPLOADING");

    public TResult Match<TResult>(Func<TResult> onProbing,
        Func<TResult> onTranscoding,
        Func<TResult> onUploading,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Probing => onProbing(),
            _ when this == Transcoding => onTranscoding(),
            _ when this == Uploading => onUploading(),
            _ => otherwise(Value)
        };

    public void Match(Action onProbing, Action onTranscoding, Action onUploading, Action<string> otherwise)
    {
        if (this == Probing) onProbing();
        else if (this == Transcoding) onTranscoding();
        else if (this == Uploading) onUploading();
        else otherwise(Value);
    }
}
