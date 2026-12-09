using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify how MediaConvert handles the display definition segment (DDS). To exclude the DDS from this set of captions: Keep the default, None. To include the DDS: Choose Specified. When you do, also specify the offset coordinates of the display window with DDS x-coordinate and DDS y-coordinate. To include the DDS, but not include display window data: Choose No display window. When you do, you can write position metadata to the page composition segment (PCS) with DDS x-coordinate and DDS y-coordinate. For video resolutions with a height of 576 pixels or less, MediaConvert doesn't include the DDS,
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DdsHandling>))]
public sealed class DdsHandling : OpenStringEnum<DdsHandling>
{
    private DdsHandling(string value) : base(value)
    {
    }

    public static readonly DdsHandling None = new("NONE");

    public static readonly DdsHandling Specified = new("SPECIFIED");

    public static readonly DdsHandling NoDisplayWindow = new("NO_DISPLAY_WINDOW");

    public static readonly DdsHandling SpecifiedOptimal = new("SPECIFIED_OPTIMAL");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onSpecified,
        Func<TResult> onNoDisplayWindow,
        Func<TResult> onSpecifiedOptimal,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Specified => onSpecified(),
            _ when this == NoDisplayWindow => onNoDisplayWindow(),
            _ when this == SpecifiedOptimal => onSpecifiedOptimal(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone,
        Action onSpecified,
        Action onNoDisplayWindow,
        Action onSpecifiedOptimal,
        Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Specified) onSpecified();
        else if (this == NoDisplayWindow) onNoDisplayWindow();
        else if (this == SpecifiedOptimal) onSpecifiedOptimal();
        else otherwise(Value);
    }
}
