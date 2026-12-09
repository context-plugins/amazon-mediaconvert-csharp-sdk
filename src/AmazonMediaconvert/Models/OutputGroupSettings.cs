using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Extensions;
using AmazonMediaconvert.Core.Models;
using AmazonMediaconvert.Models.Enums;

namespace AmazonMediaconvert.Models;

public record OutputGroupSettings
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CmafGroupSettings")]
    public CmafGroupSettings? CmafGroupSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DashIsoGroupSettings")]
    public DashIsoGroupSettings? DashIsoGroupSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FileGroupSettings")]
    public FileGroupSettings? FileGroupSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HlsGroupSettings")]
    public HlsGroupSettings? HlsGroupSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MsSmoothGroupSettings")]
    public MsSmoothGroupSettings? MsSmoothGroupSettings { get; init; }

    /// <summary>
    /// Optionally choose one or more per frame metric reports to generate along with your output. You can use these metrics to analyze your video output according to one or more commonly used image quality metrics. You can specify per frame metrics for output groups or for individual outputs. When you do, MediaConvert writes a CSV (Comma-Separated Values) file to your S3 output destination, named after the output name and metric type. For example: videofile_PSNR.csv Jobs that generate per frame metrics will take longer to complete, depending on the resolution and complexity of your output. For exampl
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PerFrameMetrics")]
    public IReadOnlyList<PerFrameMetric>? PerFrameMetrics { get; init; }

    /// <summary>
    /// Type of output group (File group, Apple HLS, DASH ISO, Microsoft Smooth Streaming, CMAF)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeOutputGroupSettings? Type { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OutputGroupSettings? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CmafGroupSettings.ValueEquals(other.CmafGroupSettings)
            && DashIsoGroupSettings.ValueEquals(other.DashIsoGroupSettings)
            && FileGroupSettings.ValueEquals(other.FileGroupSettings)
            && HlsGroupSettings.ValueEquals(other.HlsGroupSettings)
            && MsSmoothGroupSettings.ValueEquals(other.MsSmoothGroupSettings)
            && PerFrameMetrics.ValueEquals(other.PerFrameMetrics)
            && Type.ValueEquals(other.Type)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CmafGroupSettings);
        hash.AddValue(DashIsoGroupSettings);
        hash.AddValue(FileGroupSettings);
        hash.AddValue(HlsGroupSettings);
        hash.AddValue(MsSmoothGroupSettings);
        hash.AddValue(PerFrameMetrics);
        hash.AddValue(Type);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
