using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Choose the scan line type for the output. Keep the default value, Progressive, to create a progressive output, regardless of the scan type of your input. To create an interlaced output, choose Top field first or Follow, default top. Outputs that you create with this profile are always top field first when they are interlaced. When you create an interlaced output, set your output frame rate to 25 or 29.97.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InterlaceModeXavcHdIntraCbgProfileSettings>))]
public sealed class InterlaceModeXavcHdIntraCbgProfileSettings : OpenStringEnum<InterlaceModeXavcHdIntraCbgProfileSettings>
{
    private InterlaceModeXavcHdIntraCbgProfileSettings(string value) : base(value)
    {
    }

    public static readonly InterlaceModeXavcHdIntraCbgProfileSettings Progressive = new("PROGRESSIVE");

    public static readonly InterlaceModeXavcHdIntraCbgProfileSettings TopField = new("TOP_FIELD");

    public static readonly InterlaceModeXavcHdIntraCbgProfileSettings BottomField = new("BOTTOM_FIELD");

    public static readonly InterlaceModeXavcHdIntraCbgProfileSettings FollowTopField = new("FOLLOW_TOP_FIELD");

    public static readonly InterlaceModeXavcHdIntraCbgProfileSettings FollowBottomField = new("FOLLOW_BOTTOM_FIELD");

    public TResult Match<TResult>(Func<TResult> onProgressive,
        Func<TResult> onTopField,
        Func<TResult> onBottomField,
        Func<TResult> onFollowTopField,
        Func<TResult> onFollowBottomField,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Progressive => onProgressive(),
            _ when this == TopField => onTopField(),
            _ when this == BottomField => onBottomField(),
            _ when this == FollowTopField => onFollowTopField(),
            _ when this == FollowBottomField => onFollowBottomField(),
            _ => otherwise(Value)
        };

    public void Match(Action onProgressive,
        Action onTopField,
        Action onBottomField,
        Action onFollowTopField,
        Action onFollowBottomField,
        Action<string> otherwise)
    {
        if (this == Progressive) onProgressive();
        else if (this == TopField) onTopField();
        else if (this == BottomField) onBottomField();
        else if (this == FollowTopField) onFollowTopField();
        else if (this == FollowBottomField) onFollowBottomField();
        else otherwise(Value);
    }
}
