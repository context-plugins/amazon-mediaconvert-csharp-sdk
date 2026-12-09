using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// To create assets that have the same TIC values in each audio track, keep the default value Share TICs. To create assets that have unique TIC values for each audio track, choose Use unique TICs.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UniqueTicPerAudioTrack>))]
public sealed class UniqueTicPerAudioTrack : OpenStringEnum<UniqueTicPerAudioTrack>
{
    private UniqueTicPerAudioTrack(string value) : base(value)
    {
    }

    public static readonly UniqueTicPerAudioTrack ReserveUniqueTicsPerTrack = new("RESERVE_UNIQUE_TICS_PER_TRACK");

    public static readonly UniqueTicPerAudioTrack SameTicsPerTrack = new("SAME_TICS_PER_TRACK");

    public TResult Match<TResult>(Func<TResult> onReserveUniqueTicsPerTrack,
        Func<TResult> onSameTicsPerTrack,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ReserveUniqueTicsPerTrack => onReserveUniqueTicsPerTrack(),
            _ when this == SameTicsPerTrack => onSameTicsPerTrack(),
            _ => otherwise(Value)
        };

    public void Match(Action onReserveUniqueTicsPerTrack, Action onSameTicsPerTrack, Action<string> otherwise)
    {
        if (this == ReserveUniqueTicsPerTrack) onReserveUniqueTicsPerTrack();
        else if (this == SameTicsPerTrack) onSameTicsPerTrack();
        else otherwise(Value);
    }
}
