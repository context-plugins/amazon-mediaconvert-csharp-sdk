using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// When you use DRM with CMAF outputs, choose whether the service writes the 128-bit encryption initialization vector in the HLS and DASH manifests.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InitializationVectorInManifest>))]
public sealed class InitializationVectorInManifest : OpenStringEnum<InitializationVectorInManifest>
{
    private InitializationVectorInManifest(string value) : base(value)
    {
    }

    public static readonly InitializationVectorInManifest Include = new("INCLUDE");

    public static readonly InitializationVectorInManifest Exclude = new("EXCLUDE");

    public TResult Match<TResult>(Func<TResult> onInclude, Func<TResult> onExclude, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Include => onInclude(),
            _ when this == Exclude => onExclude(),
            _ => otherwise(Value)
        };

    public void Match(Action onInclude, Action onExclude, Action<string> otherwise)
    {
        if (this == Include) onInclude();
        else if (this == Exclude) onExclude();
        else otherwise(Value);
    }
}
