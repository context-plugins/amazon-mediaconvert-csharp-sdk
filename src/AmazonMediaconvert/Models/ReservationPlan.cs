using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Models;

public record ReservationPlan
{
    /// <summary>
    /// The length of the term of your reserved queue pricing plan commitment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Commitment")]
    public Commitment? Commitment { get; init; }

    /// <summary>
    /// The timestamp in epoch seconds for when the current pricing plan term for this reserved queue expires.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpiresAt")]
    public DateTimeOffset? ExpiresAt { get; init; }

    /// <summary>
    /// The timestamp in epoch seconds for when you set up the current pricing plan for this reserved queue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PurchasedAt")]
    public DateTimeOffset? PurchasedAt { get; init; }

    /// <summary>
    /// Specifies whether the term of your reserved queue pricing plan is automatically extended (AUTO_RENEW) or expires (EXPIRE) at the end of the term.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RenewalType")]
    public RenewalType? RenewalType { get; init; }

    /// <summary>
    /// Specifies the number of reserved transcode slots (RTS) for this queue. The number of RTS determines how many jobs the queue can process in parallel; each RTS can process one job at a time. When you increase this number, you extend your existing commitment with a new 12-month commitment for a larger number of RTS. The new commitment begins when you purchase the additional capacity. You can't decrease the number of RTS in your reserved queue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservedSlots")]
    public int? ReservedSlots { get; init; }

    /// <summary>
    /// Specifies whether the pricing plan for your reserved queue is ACTIVE or EXPIRED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAwsElementalMediaConvertQueuesApi? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
