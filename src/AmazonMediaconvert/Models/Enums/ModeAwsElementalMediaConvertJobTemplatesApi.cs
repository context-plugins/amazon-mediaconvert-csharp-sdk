using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the conditions when the service will run your job with accelerated transcoding.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ModeAwsElementalMediaConvertJobTemplatesApi>))]
public sealed class ModeAwsElementalMediaConvertJobTemplatesApi : OpenStringEnum<ModeAwsElementalMediaConvertJobTemplatesApi>
{
    private ModeAwsElementalMediaConvertJobTemplatesApi(string value) : base(value)
    {
    }

    public static readonly ModeAwsElementalMediaConvertJobTemplatesApi Disabled = new("DISABLED");

    public static readonly ModeAwsElementalMediaConvertJobTemplatesApi Enabled = new("ENABLED");

    public static readonly ModeAwsElementalMediaConvertJobTemplatesApi Preferred = new("PREFERRED");

    public TResult Match<TResult>(Func<TResult> onDisabled,
        Func<TResult> onEnabled,
        Func<TResult> onPreferred,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disabled => onDisabled(),
            _ when this == Enabled => onEnabled(),
            _ when this == Preferred => onPreferred(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisabled, Action onEnabled, Action onPreferred, Action<string> otherwise)
    {
        if (this == Disabled) onDisabled();
        else if (this == Enabled) onEnabled();
        else if (this == Preferred) onPreferred();
        else otherwise(Value);
    }
}
