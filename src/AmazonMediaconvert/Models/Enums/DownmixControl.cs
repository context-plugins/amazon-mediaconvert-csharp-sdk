using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify whether MediaConvert should use any downmix metadata from your input file. Keep the default value, Custom to provide downmix values in your job settings. Choose Follow source to use the metadata from your input. Related settings--Use these settings to specify your downmix values: Left only/Right only surround, Left total/Right total surround, Left total/Right total center, Left only/Right only center, and Stereo downmix. When you keep Custom for Downmix control and you don't specify values for the related settings, MediaConvert uses default values for those settings.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DownmixControl>))]
public sealed class DownmixControl : OpenStringEnum<DownmixControl>
{
    private DownmixControl(string value) : base(value)
    {
    }

    public static readonly DownmixControl Specified = new("SPECIFIED");

    public static readonly DownmixControl InitializeFromSource = new("INITIALIZE_FROM_SOURCE");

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
