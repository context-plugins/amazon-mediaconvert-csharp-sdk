using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify how MediaConvert maps brightness and colors from your HDR input to your SDR output. The mode that you select represents a creative choice, with different tradeoffs in the details and tones of your output. To maintain details in bright or saturated areas of your output: Choose Preserve details. For some sources, your SDR output may look less bright and less saturated when compared to your HDR source. MediaConvert automatically applies this mode for HLG sources, regardless of your choice. For a bright and saturated output: Choose Vibrant. We recommend that you choose this mode when any o
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HdrToSdrToneMapper>))]
public sealed class HdrToSdrToneMapper : OpenStringEnum<HdrToSdrToneMapper>
{
    private HdrToSdrToneMapper(string value) : base(value)
    {
    }

    public static readonly HdrToSdrToneMapper PreserveDetails = new("PRESERVE_DETAILS");

    public static readonly HdrToSdrToneMapper Vibrant = new("VIBRANT");

    public TResult Match<TResult>(Func<TResult> onPreserveDetails,
        Func<TResult> onVibrant,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PreserveDetails => onPreserveDetails(),
            _ when this == Vibrant => onVibrant(),
            _ => otherwise(Value)
        };

    public void Match(Action onPreserveDetails, Action onVibrant, Action<string> otherwise)
    {
        if (this == PreserveDetails) onPreserveDetails();
        else if (this == Vibrant) onVibrant();
        else otherwise(Value);
    }
}
