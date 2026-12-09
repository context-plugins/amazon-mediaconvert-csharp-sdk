using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// A job's share status can be NOT_SHARED, INITIATED, or SHARED
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ShareStatus>))]
public sealed class ShareStatus : OpenStringEnum<ShareStatus>
{
    private ShareStatus(string value) : base(value)
    {
    }

    public static readonly ShareStatus NotShared = new("NOT_SHARED");

    public static readonly ShareStatus Initiated = new("INITIATED");

    public static readonly ShareStatus Shared = new("SHARED");

    public TResult Match<TResult>(Func<TResult> onNotShared,
        Func<TResult> onInitiated,
        Func<TResult> onShared,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NotShared => onNotShared(),
            _ when this == Initiated => onInitiated(),
            _ when this == Shared => onShared(),
            _ => otherwise(Value)
        };

    public void Match(Action onNotShared, Action onInitiated, Action onShared, Action<string> otherwise)
    {
        if (this == NotShared) onNotShared();
        else if (this == Initiated) onInitiated();
        else if (this == Shared) onShared();
        else otherwise(Value);
    }
}
