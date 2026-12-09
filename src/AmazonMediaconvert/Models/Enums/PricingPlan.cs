using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specifies whether the pricing plan for the queue is on-demand or reserved. For on-demand, you pay per minute, billed in increments of .01 minute. For reserved, you pay for the transcoding capacity of the entire queue, regardless of how much or how little you use it. Reserved pricing requires a 12-month commitment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PricingPlan>))]
public sealed class PricingPlan : OpenStringEnum<PricingPlan>
{
    private PricingPlan(string value) : base(value)
    {
    }

    public static readonly PricingPlan OnDemand = new("ON_DEMAND");

    public static readonly PricingPlan Reserved = new("RESERVED");

    public TResult Match<TResult>(Func<TResult> onOnDemand,
        Func<TResult> onReserved,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OnDemand => onOnDemand(),
            _ when this == Reserved => onReserved(),
            _ => otherwise(Value)
        };

    public void Match(Action onOnDemand, Action onReserved, Action<string> otherwise)
    {
        if (this == OnDemand) onOnDemand();
        else if (this == Reserved) onReserved();
        else otherwise(Value);
    }
}
