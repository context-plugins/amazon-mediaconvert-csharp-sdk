using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify how the value for bandwidth is determined for each video Representation in your output MPD manifest. We recommend that you choose a MPD manifest bandwidth type that is compatible with your downstream player configuration. Max: Use the same value that you specify for Max bitrate in the video output, in bits per second. Average: Use the calculated average bitrate of the encoded video output, in bits per second.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MpdManifestBandwidthType>))]
public sealed class MpdManifestBandwidthType : OpenStringEnum<MpdManifestBandwidthType>
{
    private MpdManifestBandwidthType(string value) : base(value)
    {
    }

    public static readonly MpdManifestBandwidthType Average = new("AVERAGE");

    public static readonly MpdManifestBandwidthType Max = new("MAX");

    public TResult Match<TResult>(Func<TResult> onAverage, Func<TResult> onMax, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Average => onAverage(),
            _ when this == Max => onMax(),
            _ => otherwise(Value)
        };

    public void Match(Action onAverage, Action onMax, Action<string> otherwise)
    {
        if (this == Average) onAverage();
        else if (this == Max) onMax();
        else otherwise(Value);
    }
}
