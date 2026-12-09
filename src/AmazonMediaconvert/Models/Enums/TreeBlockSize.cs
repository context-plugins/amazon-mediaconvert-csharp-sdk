using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Select the tree block size used for encoding. If you enter "auto", the encoder will pick the best size. If you are setting up the picture as a tile, you must set this to 32x32. In all other configurations, you typically enter "auto".
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TreeBlockSize>))]
public sealed class TreeBlockSize : OpenStringEnum<TreeBlockSize>
{
    private TreeBlockSize(string value) : base(value)
    {
    }

    public static readonly TreeBlockSize Auto = new("AUTO");

    public static readonly TreeBlockSize TreeSize32X32 = new("TREE_SIZE_32X32");

    public TResult Match<TResult>(Func<TResult> onAuto,
        Func<TResult> onTreeSize32X32,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Auto => onAuto(),
            _ when this == TreeSize32X32 => onTreeSize32X32(),
            _ => otherwise(Value)
        };

    public void Match(Action onAuto, Action onTreeSize32X32, Action<string> otherwise)
    {
        if (this == Auto) onAuto();
        else if (this == TreeSize32X32) onTreeSize32X32();
        else otherwise(Value);
    }
}
