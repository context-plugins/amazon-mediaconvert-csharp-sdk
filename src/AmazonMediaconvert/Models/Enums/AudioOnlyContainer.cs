using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Use this setting only in audio-only outputs. Choose MPEG-2 Transport Stream (M2TS) to create a file in an MPEG2-TS container. Keep the default value Automatic to create an audio-only file in a raw container. Regardless of the value that you specify here, if this output has video, the service will place the output into an MPEG2-TS container.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AudioOnlyContainer>))]
public sealed class AudioOnlyContainer : OpenStringEnum<AudioOnlyContainer>
{
    private AudioOnlyContainer(string value) : base(value)
    {
    }

    public static readonly AudioOnlyContainer Automatic = new("AUTOMATIC");

    public static readonly AudioOnlyContainer M2Ts = new("M2TS");

    public TResult Match<TResult>(Func<TResult> onAutomatic, Func<TResult> onM2Ts, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Automatic => onAutomatic(),
            _ when this == M2Ts => onM2Ts(),
            _ => otherwise(Value)
        };

    public void Match(Action onAutomatic, Action onM2Ts, Action<string> otherwise)
    {
        if (this == Automatic) onAutomatic();
        else if (this == M2Ts) onM2Ts();
        else otherwise(Value);
    }
}
