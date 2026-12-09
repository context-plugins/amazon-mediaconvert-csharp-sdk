using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// If set to ATTENUATE_3_DB, applies a 3 dB attenuation to the surround channels. Only used for 3/2 coding mode.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttenuationControl>))]
public sealed class AttenuationControl : OpenStringEnum<AttenuationControl>
{
    private AttenuationControl(string value) : base(value)
    {
    }

    public static readonly AttenuationControl Attenuate3Db = new("ATTENUATE_3_DB");

    public static readonly AttenuationControl None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onAttenuate3Db,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Attenuate3Db => onAttenuate3Db(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onAttenuate3Db, Action onNone, Action<string> otherwise)
    {
        if (this == Attenuate3Db) onAttenuate3Db();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
