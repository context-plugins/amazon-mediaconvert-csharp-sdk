using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Selects between the DVB and ATSC buffer models for Dolby Digital audio.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AudioBufferModel>))]
public sealed class AudioBufferModel : OpenStringEnum<AudioBufferModel>
{
    private AudioBufferModel(string value) : base(value)
    {
    }

    public static readonly AudioBufferModel Dvb = new("DVB");

    public static readonly AudioBufferModel Atsc = new("ATSC");

    public TResult Match<TResult>(Func<TResult> onDvb, Func<TResult> onAtsc, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Dvb => onDvb(),
            _ when this == Atsc => onAtsc(),
            _ => otherwise(Value)
        };

    public void Match(Action onDvb, Action onAtsc, Action<string> otherwise)
    {
        if (this == Dvb) onDvb();
        else if (this == Atsc) onAtsc();
        else otherwise(Value);
    }
}
