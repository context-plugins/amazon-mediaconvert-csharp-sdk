using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Controls what buffer model to use for accurate interleaving. If set to MULTIPLEX, use multiplex buffer model. If set to NONE, this can lead to lower latency, but low-memory devices may not be able to play back the stream without interruptions.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BufferModel>))]
public sealed class BufferModel : OpenStringEnum<BufferModel>
{
    private BufferModel(string value) : base(value)
    {
    }

    public static readonly BufferModel Multiplex = new("MULTIPLEX");

    public static readonly BufferModel None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onMultiplex, Func<TResult> onNone, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Multiplex => onMultiplex(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onMultiplex, Action onNone, Action<string> otherwise)
    {
        if (this == Multiplex) onMultiplex();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
