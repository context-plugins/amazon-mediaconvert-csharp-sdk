using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the bitstream mode for the E-AC-3 stream that the encoder emits. For more information about the EAC3 bitstream mode, see ATSC A/52-2012 (Annex E).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BitstreamModeEac3AtmosSettings>))]
public sealed class BitstreamModeEac3AtmosSettings : OpenStringEnum<BitstreamModeEac3AtmosSettings>
{
    private BitstreamModeEac3AtmosSettings(string value) : base(value)
    {
    }

    public static readonly BitstreamModeEac3AtmosSettings CompleteMain = new("COMPLETE_MAIN");

    public TResult Match<TResult>(Func<TResult> onCompleteMain, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CompleteMain => onCompleteMain(),
            _ => otherwise(Value)
        };

    public void Match(Action onCompleteMain, Action<string> otherwise)
    {
        if (this == CompleteMain) onCompleteMain();
        else otherwise(Value);
    }
}
