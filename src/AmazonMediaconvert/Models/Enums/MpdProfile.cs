using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify whether your DASH profile is on-demand or main. When you choose Main profile, the service signals urn:mpeg:dash:profile:isoff-main:2011 in your .mpd DASH manifest. When you choose On-demand, the service signals urn:mpeg:dash:profile:isoff-on-demand:2011 in your .mpd. When you choose On-demand, you must also set the output group setting Segment control to Single file.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MpdProfile>))]
public sealed class MpdProfile : OpenStringEnum<MpdProfile>
{
    private MpdProfile(string value) : base(value)
    {
    }

    public static readonly MpdProfile MainProfile = new("MAIN_PROFILE");

    public static readonly MpdProfile OnDemandProfile = new("ON_DEMAND_PROFILE");

    public TResult Match<TResult>(Func<TResult> onMainProfile,
        Func<TResult> onOnDemandProfile,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MainProfile => onMainProfile(),
            _ when this == OnDemandProfile => onOnDemandProfile(),
            _ => otherwise(Value)
        };

    public void Match(Action onMainProfile, Action onOnDemandProfile, Action<string> otherwise)
    {
        if (this == MainProfile) onMainProfile();
        else if (this == OnDemandProfile) onOnDemandProfile();
        else otherwise(Value);
    }
}
