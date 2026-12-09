using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the XAVC Intra 4k (VBR) Class to set the bitrate of your output. Outputs of the same class have similar image quality over the operating points that are valid for that class.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<XavcClassXavc4KIntraVbrProfileSettings>))]
public sealed class XavcClassXavc4KIntraVbrProfileSettings : OpenStringEnum<XavcClassXavc4KIntraVbrProfileSettings>
{
    private XavcClassXavc4KIntraVbrProfileSettings(string value) : base(value)
    {
    }

    public static readonly XavcClassXavc4KIntraVbrProfileSettings Class100 = new("CLASS_100");

    public static readonly XavcClassXavc4KIntraVbrProfileSettings Class300 = new("CLASS_300");

    public static readonly XavcClassXavc4KIntraVbrProfileSettings Class480 = new("CLASS_480");

    public TResult Match<TResult>(Func<TResult> onClass100,
        Func<TResult> onClass300,
        Func<TResult> onClass480,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Class100 => onClass100(),
            _ when this == Class300 => onClass300(),
            _ when this == Class480 => onClass480(),
            _ => otherwise(Value)
        };

    public void Match(Action onClass100, Action onClass300, Action onClass480, Action<string> otherwise)
    {
        if (this == Class100) onClass100();
        else if (this == Class300) onClass300();
        else if (this == Class480) onClass480();
        else otherwise(Value);
    }
}
