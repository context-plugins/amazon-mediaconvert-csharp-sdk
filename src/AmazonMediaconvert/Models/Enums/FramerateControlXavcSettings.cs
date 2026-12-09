using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// If you are using the console, use the Frame rate setting to specify the frame rate for this output. If you want to keep the same frame rate as the input video, choose Follow source. If you want to do frame rate conversion, choose a frame rate from the dropdown list. The framerates shown in the dropdown list are decimal approximations of fractions.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FramerateControlXavcSettings>))]
public sealed class FramerateControlXavcSettings : OpenStringEnum<FramerateControlXavcSettings>
{
    private FramerateControlXavcSettings(string value) : base(value)
    {
    }

    public static readonly FramerateControlXavcSettings InitializeFromSource = new("INITIALIZE_FROM_SOURCE");

    public static readonly FramerateControlXavcSettings Specified = new("SPECIFIED");

    public TResult Match<TResult>(Func<TResult> onInitializeFromSource,
        Func<TResult> onSpecified,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InitializeFromSource => onInitializeFromSource(),
            _ when this == Specified => onSpecified(),
            _ => otherwise(Value)
        };

    public void Match(Action onInitializeFromSource, Action onSpecified, Action<string> otherwise)
    {
        if (this == InitializeFromSource) onInitializeFromSource();
        else if (this == Specified) onSpecified();
        else otherwise(Value);
    }
}
