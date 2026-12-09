using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Required when you set Dolby Vision Profile to Profile 8.1. When you set Content mapping to None, content mapping is not applied to the HDR10-compatible signal. Depending on the source peak nit level, clipping might occur on HDR devices without Dolby Vision. When you set Content mapping to HDR10 1000, the transcoder creates a 1,000 nits peak HDR10-compatible signal by applying static content mapping to the source. This mode is speed-optimized for PQ10 sources with metadata that is created from analysis. For graded Dolby Vision content, be aware that creative intent might not be guaranteed with
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Mapping>))]
public sealed class Mapping : OpenStringEnum<Mapping>
{
    private Mapping(string value) : base(value)
    {
    }

    public static readonly Mapping Hdr10Nomap = new("HDR10_NOMAP");

    public static readonly Mapping Hdr101000 = new("HDR10_1000");

    public TResult Match<TResult>(Func<TResult> onHdr10Nomap,
        Func<TResult> onHdr101000,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Hdr10Nomap => onHdr10Nomap(),
            _ when this == Hdr101000 => onHdr101000(),
            _ => otherwise(Value)
        };

    public void Match(Action onHdr10Nomap, Action onHdr101000, Action<string> otherwise)
    {
        if (this == Hdr10Nomap) onHdr10Nomap();
        else if (this == Hdr101000) onHdr101000();
        else otherwise(Value);
    }
}
