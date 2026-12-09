using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Use Position under Timecode burn-in to specify the location the burned-in timecode on output video.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Position>))]
public sealed class Position : OpenStringEnum<Position>
{
    private Position(string value) : base(value)
    {
    }

    public static readonly Position TopCenter = new("TOP_CENTER");

    public static readonly Position TopLeft = new("TOP_LEFT");

    public static readonly Position TopRight = new("TOP_RIGHT");

    public static readonly Position MiddleLeft = new("MIDDLE_LEFT");

    public static readonly Position MiddleCenter = new("MIDDLE_CENTER");

    public static readonly Position MiddleRight = new("MIDDLE_RIGHT");

    public static readonly Position BottomLeft = new("BOTTOM_LEFT");

    public static readonly Position BottomCenter = new("BOTTOM_CENTER");

    public static readonly Position BottomRight = new("BOTTOM_RIGHT");

    public TResult Match<TResult>(Func<TResult> onTopCenter,
        Func<TResult> onTopLeft,
        Func<TResult> onTopRight,
        Func<TResult> onMiddleLeft,
        Func<TResult> onMiddleCenter,
        Func<TResult> onMiddleRight,
        Func<TResult> onBottomLeft,
        Func<TResult> onBottomCenter,
        Func<TResult> onBottomRight,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TopCenter => onTopCenter(),
            _ when this == TopLeft => onTopLeft(),
            _ when this == TopRight => onTopRight(),
            _ when this == MiddleLeft => onMiddleLeft(),
            _ when this == MiddleCenter => onMiddleCenter(),
            _ when this == MiddleRight => onMiddleRight(),
            _ when this == BottomLeft => onBottomLeft(),
            _ when this == BottomCenter => onBottomCenter(),
            _ when this == BottomRight => onBottomRight(),
            _ => otherwise(Value)
        };

    public void Match(Action onTopCenter,
        Action onTopLeft,
        Action onTopRight,
        Action onMiddleLeft,
        Action onMiddleCenter,
        Action onMiddleRight,
        Action onBottomLeft,
        Action onBottomCenter,
        Action onBottomRight,
        Action<string> otherwise)
    {
        if (this == TopCenter) onTopCenter();
        else if (this == TopLeft) onTopLeft();
        else if (this == TopRight) onTopRight();
        else if (this == MiddleLeft) onMiddleLeft();
        else if (this == MiddleCenter) onMiddleCenter();
        else if (this == MiddleRight) onMiddleRight();
        else if (this == BottomLeft) onBottomLeft();
        else if (this == BottomCenter) onBottomCenter();
        else if (this == BottomRight) onBottomRight();
        else otherwise(Value);
    }
}
