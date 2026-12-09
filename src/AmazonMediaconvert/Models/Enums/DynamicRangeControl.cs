using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify whether MediaConvert should use any dynamic range control metadata from your input file. Keep the default value, Custom, to provide dynamic range control values in your job settings. Choose Follow source to use the metadata from your input. Related settings--Use these settings to specify your dynamic range control values: Dynamic range compression line and Dynamic range compression RF. When you keep the value Custom for Dynamic range control and you don't specify values for the related settings, MediaConvert uses default values for those settings.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DynamicRangeControl>))]
public sealed class DynamicRangeControl : OpenStringEnum<DynamicRangeControl>
{
    private DynamicRangeControl(string value) : base(value)
    {
    }

    public static readonly DynamicRangeControl Specified = new("SPECIFIED");

    public static readonly DynamicRangeControl InitializeFromSource = new("INITIALIZE_FROM_SOURCE");

    public TResult Match<TResult>(Func<TResult> onSpecified,
        Func<TResult> onInitializeFromSource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Specified => onSpecified(),
            _ when this == InitializeFromSource => onInitializeFromSource(),
            _ => otherwise(Value)
        };

    public void Match(Action onSpecified, Action onInitializeFromSource, Action<string> otherwise)
    {
        if (this == Specified) onSpecified();
        else if (this == InitializeFromSource) onInitializeFromSource();
        else otherwise(Value);
    }
}
