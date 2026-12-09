using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// The Initialization Vector is a 128-bit number used in conjunction with the key for encrypting blocks. If set to INCLUDE, Initialization Vector is listed in the manifest. Otherwise Initialization Vector is not in the manifest.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InitializationVectorInManifestHlsEncryptionSettings>))]
public sealed class InitializationVectorInManifestHlsEncryptionSettings : OpenStringEnum<InitializationVectorInManifestHlsEncryptionSettings>
{
    private InitializationVectorInManifestHlsEncryptionSettings(string value) : base(value)
    {
    }

    public static readonly InitializationVectorInManifestHlsEncryptionSettings Include = new("INCLUDE");

    public static readonly InitializationVectorInManifestHlsEncryptionSettings Exclude = new("EXCLUDE");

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
