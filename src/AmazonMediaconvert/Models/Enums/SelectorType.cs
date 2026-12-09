using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify how MediaConvert selects audio content within your input. The default is Track. PID: Select audio by specifying the Packet Identifier (PID) values for MPEG Transport Stream inputs. Use this when you know the exact PID values of your audio streams. Track: Default. Select audio by track number. This is the most common option and works with most input container formats. If more types of audio data get recognized in the future, these numberings may shift, but the numberings used for Stream mode will not. Language code: Select audio by language using an ISO 639-2 or ISO 639-3 three-letter c
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SelectorType>))]
public sealed class SelectorType : OpenStringEnum<SelectorType>
{
    private SelectorType(string value) : base(value)
    {
    }

    public static readonly SelectorType Pid = new("PID");

    public static readonly SelectorType Track = new("TRACK");

    public static readonly SelectorType LanguageCode = new("LANGUAGE_CODE");

    public static readonly SelectorType HlsRenditionGroup = new("HLS_RENDITION_GROUP");

    public static readonly SelectorType AllPcm = new("ALL_PCM");

    public static readonly SelectorType Stream = new("STREAM");

    public TResult Match<TResult>(Func<TResult> onPid,
        Func<TResult> onTrack,
        Func<TResult> onLanguageCode,
        Func<TResult> onHlsRenditionGroup,
        Func<TResult> onAllPcm,
        Func<TResult> onStream,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pid => onPid(),
            _ when this == Track => onTrack(),
            _ when this == LanguageCode => onLanguageCode(),
            _ when this == HlsRenditionGroup => onHlsRenditionGroup(),
            _ when this == AllPcm => onAllPcm(),
            _ when this == Stream => onStream(),
            _ => otherwise(Value)
        };

    public void Match(Action onPid,
        Action onTrack,
        Action onLanguageCode,
        Action onHlsRenditionGroup,
        Action onAllPcm,
        Action onStream,
        Action<string> otherwise)
    {
        if (this == Pid) onPid();
        else if (this == Track) onTrack();
        else if (this == LanguageCode) onLanguageCode();
        else if (this == HlsRenditionGroup) onHlsRenditionGroup();
        else if (this == AllPcm) onAllPcm();
        else if (this == Stream) onStream();
        else otherwise(Value);
    }
}
