using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Optionally include or suppress markers at the end of your output that signal the end of the video stream. To include end of stream markers: Leave blank or keep the default value, Include. To not include end of stream markers: Choose Suppress. This is useful when your output will be inserted into another stream.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EndOfStreamMarkers>))]
public sealed class EndOfStreamMarkers : OpenStringEnum<EndOfStreamMarkers>
{
    private EndOfStreamMarkers(string value) : base(value)
    {
    }

    public static readonly EndOfStreamMarkers Include = new("INCLUDE");

    public static readonly EndOfStreamMarkers Suppress = new("SUPPRESS");

    public TResult Match<TResult>(Func<TResult> onInclude, Func<TResult> onSuppress, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Include => onInclude(),
            _ when this == Suppress => onSuppress(),
            _ => otherwise(Value)
        };

    public void Match(Action onInclude, Action onSuppress, Action<string> otherwise)
    {
        if (this == Include) onInclude();
        else if (this == Suppress) onSuppress();
        else otherwise(Value);
    }
}
