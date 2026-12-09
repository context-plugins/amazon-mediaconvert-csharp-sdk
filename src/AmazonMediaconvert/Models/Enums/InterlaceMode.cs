using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Choose the scan line type for the output. Keep the default value, Progressive to create a progressive output, regardless of the scan type of your input. Use Top field first or Bottom field first to create an output that's interlaced with the same field polarity throughout. Use Follow, default top or Follow, default bottom to produce outputs with the same field polarity as the source. For jobs that have multiple inputs, the output field polarity might change over the course of the output. Follow behavior depends on the input scan type. If the source is interlaced, the output will be interlaced
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InterlaceMode>))]
public sealed class InterlaceMode : OpenStringEnum<InterlaceMode>
{
    private InterlaceMode(string value) : base(value)
    {
    }

    public static readonly InterlaceMode Progressive = new("PROGRESSIVE");

    public static readonly InterlaceMode TopField = new("TOP_FIELD");

    public static readonly InterlaceMode BottomField = new("BOTTOM_FIELD");

    public static readonly InterlaceMode FollowTopField = new("FOLLOW_TOP_FIELD");

    public static readonly InterlaceMode FollowBottomField = new("FOLLOW_BOTTOM_FIELD");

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
