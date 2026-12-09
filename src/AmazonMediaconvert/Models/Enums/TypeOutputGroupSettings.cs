using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Type of output group (File group, Apple HLS, DASH ISO, Microsoft Smooth Streaming, CMAF)
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeOutputGroupSettings>))]
public sealed class TypeOutputGroupSettings : OpenStringEnum<TypeOutputGroupSettings>
{
    private TypeOutputGroupSettings(string value) : base(value)
    {
    }

    public static readonly TypeOutputGroupSettings HlsGroupSettings = new("HLS_GROUP_SETTINGS");

    public static readonly TypeOutputGroupSettings DashIsoGroupSettings = new("DASH_ISO_GROUP_SETTINGS");

    public static readonly TypeOutputGroupSettings FileGroupSettings = new("FILE_GROUP_SETTINGS");

    public static readonly TypeOutputGroupSettings MsSmoothGroupSettings = new("MS_SMOOTH_GROUP_SETTINGS");

    public static readonly TypeOutputGroupSettings CmafGroupSettings = new("CMAF_GROUP_SETTINGS");

    public TResult Match<TResult>(Func<TResult> onHlsGroupSettings,
        Func<TResult> onDashIsoGroupSettings,
        Func<TResult> onFileGroupSettings,
        Func<TResult> onMsSmoothGroupSettings,
        Func<TResult> onCmafGroupSettings,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == HlsGroupSettings => onHlsGroupSettings(),
            _ when this == DashIsoGroupSettings => onDashIsoGroupSettings(),
            _ when this == FileGroupSettings => onFileGroupSettings(),
            _ when this == MsSmoothGroupSettings => onMsSmoothGroupSettings(),
            _ when this == CmafGroupSettings => onCmafGroupSettings(),
            _ => otherwise(Value)
        };

    public void Match(Action onHlsGroupSettings,
        Action onDashIsoGroupSettings,
        Action onFileGroupSettings,
        Action onMsSmoothGroupSettings,
        Action onCmafGroupSettings,
        Action<string> otherwise)
    {
        if (this == HlsGroupSettings) onHlsGroupSettings();
        else if (this == DashIsoGroupSettings) onDashIsoGroupSettings();
        else if (this == FileGroupSettings) onFileGroupSettings();
        else if (this == MsSmoothGroupSettings) onMsSmoothGroupSettings();
        else if (this == CmafGroupSettings) onCmafGroupSettings();
        else otherwise(Value);
    }
}
