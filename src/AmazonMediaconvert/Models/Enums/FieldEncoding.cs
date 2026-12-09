using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// The video encoding method for your MPEG-4 AVC output. Keep the default value, PAFF, to have MediaConvert use PAFF encoding for interlaced outputs. Choose Force field to disable PAFF encoding and create separate interlaced fields. Choose MBAFF to disable PAFF and have MediaConvert use MBAFF encoding for interlaced outputs.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FieldEncoding>))]
public sealed class FieldEncoding : OpenStringEnum<FieldEncoding>
{
    private FieldEncoding(string value) : base(value)
    {
    }

    public static readonly FieldEncoding Paff = new("PAFF");

    public static readonly FieldEncoding ForceField = new("FORCE_FIELD");

    public static readonly FieldEncoding Mbaff = new("MBAFF");

    public TResult Match<TResult>(Func<TResult> onPaff,
        Func<TResult> onForceField,
        Func<TResult> onMbaff,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Paff => onPaff(),
            _ when this == ForceField => onForceField(),
            _ when this == Mbaff => onMbaff(),
            _ => otherwise(Value)
        };

    public void Match(Action onPaff, Action onForceField, Action onMbaff, Action<string> otherwise)
    {
        if (this == Paff) onPaff();
        else if (this == ForceField) onForceField();
        else if (this == Mbaff) onMbaff();
        else otherwise(Value);
    }
}
