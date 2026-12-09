using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify job details to filter for while performing a jobs query. You specify these filters as part of a key-value pair within the JobsQueryFilter array. The following list describes which keys are available and their possible values: * queue - Your Queue's name or ARN. * status - Your job's status. (SUBMITTED | PROGRESSING | COMPLETE | CANCELED | ERROR) * fileInput - Your input file URL, or partial input file name. * jobEngineVersionRequested - The Job engine version that you requested for your job. Valid versions are in a YYYY-MM-DD format. * jobEngineVersionUsed - The Job engine version that
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Key>))]
public sealed class Key : OpenStringEnum<Key>
{
    private Key(string value) : base(value)
    {
    }

    public static readonly Key Queue = new("queue");

    public static readonly Key Status = new("status");

    public static readonly Key FileInput = new("fileInput");

    public static readonly Key JobEngineVersionRequested = new("jobEngineVersionRequested");

    public static readonly Key JobEngineVersionUsed = new("jobEngineVersionUsed");

    public static readonly Key AudioCodec = new("audioCodec");

    public static readonly Key VideoCodec = new("videoCodec");

    public static readonly Key ErrorCode = new("errorCode");

    public TResult Match<TResult>(Func<TResult> onQueue,
        Func<TResult> onStatus,
        Func<TResult> onFileInput,
        Func<TResult> onJobEngineVersionRequested,
        Func<TResult> onJobEngineVersionUsed,
        Func<TResult> onAudioCodec,
        Func<TResult> onVideoCodec,
        Func<TResult> onErrorCode,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Queue => onQueue(),
            _ when this == Status => onStatus(),
            _ when this == FileInput => onFileInput(),
            _ when this == JobEngineVersionRequested => onJobEngineVersionRequested(),
            _ when this == JobEngineVersionUsed => onJobEngineVersionUsed(),
            _ when this == AudioCodec => onAudioCodec(),
            _ when this == VideoCodec => onVideoCodec(),
            _ when this == ErrorCode => onErrorCode(),
            _ => otherwise(Value)
        };

    public void Match(Action onQueue,
        Action onStatus,
        Action onFileInput,
        Action onJobEngineVersionRequested,
        Action onJobEngineVersionUsed,
        Action onAudioCodec,
        Action onVideoCodec,
        Action onErrorCode,
        Action<string> otherwise)
    {
        if (this == Queue) onQueue();
        else if (this == Status) onStatus();
        else if (this == FileInput) onFileInput();
        else if (this == JobEngineVersionRequested) onJobEngineVersionRequested();
        else if (this == JobEngineVersionUsed) onJobEngineVersionUsed();
        else if (this == AudioCodec) onAudioCodec();
        else if (this == VideoCodec) onVideoCodec();
        else if (this == ErrorCode) onErrorCode();
        else otherwise(Value);
    }
}
