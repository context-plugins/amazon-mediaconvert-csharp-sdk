using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the XAVC Intra HD (CBG) Class to set the bitrate of your output. Outputs of the same class have similar image quality over the operating points that are valid for that class.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<XavcClassXavcHdIntraCbgProfileSettings>))]
public sealed class XavcClassXavcHdIntraCbgProfileSettings : OpenStringEnum<XavcClassXavcHdIntraCbgProfileSettings>
{
    private XavcClassXavcHdIntraCbgProfileSettings(string value) : base(value)
    {
    }

    public static readonly XavcClassXavcHdIntraCbgProfileSettings Class50 = new("CLASS_50");

    public static readonly XavcClassXavcHdIntraCbgProfileSettings Class100 = new("CLASS_100");

    public static readonly XavcClassXavcHdIntraCbgProfileSettings Class200 = new("CLASS_200");

    public TResult Match<TResult>(Func<TResult> onClass50,
        Func<TResult> onClass100,
        Func<TResult> onClass200,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Class50 => onClass50(),
            _ when this == Class100 => onClass100(),
            _ when this == Class200 => onClass200(),
            _ => otherwise(Value)
        };

    public void Match(Action onClass50, Action onClass100, Action onClass200, Action<string> otherwise)
    {
        if (this == Class50) onClass50();
        else if (this == Class100) onClass100();
        else if (this == Class200) onClass200();
        else otherwise(Value);
    }
}
