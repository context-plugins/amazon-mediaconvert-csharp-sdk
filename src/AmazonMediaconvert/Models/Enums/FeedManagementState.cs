using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Elemental Inference Feed management state.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FeedManagementState>))]
public sealed class FeedManagementState : OpenStringEnum<FeedManagementState>
{
    private FeedManagementState(string value) : base(value)
    {
    }

    public static readonly FeedManagementState Created = new("CREATED");

    public static readonly FeedManagementState Associated = new("ASSOCIATED");

    public static readonly FeedManagementState PendingDeletion = new("PENDING_DELETION");

    public static readonly FeedManagementState Deleted = new("DELETED");

    public TResult Match<TResult>(Func<TResult> onCreated,
        Func<TResult> onAssociated,
        Func<TResult> onPendingDeletion,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == Associated => onAssociated(),
            _ when this == PendingDeletion => onPendingDeletion(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated,
        Action onAssociated,
        Action onPendingDeletion,
        Action onDeleted,
        Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == Associated) onAssociated();
        else if (this == PendingDeletion) onPendingDeletion();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
