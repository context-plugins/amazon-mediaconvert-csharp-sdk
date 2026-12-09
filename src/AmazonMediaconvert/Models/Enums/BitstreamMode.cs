using System;
using System.Text.Json.Serialization;
using AmazonMediaconvert.Core.Enum;

namespace AmazonMediaconvert.Models.Enums;

/// <summary>
/// Specify the bitstream mode for the AC-3 stream that the encoder emits. For more information about the AC3 bitstream mode, see ATSC A/52-2012 (Annex E).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BitstreamMode>))]
public sealed class BitstreamMode : OpenStringEnum<BitstreamMode>
{
    private BitstreamMode(string value) : base(value)
    {
    }

    public static readonly BitstreamMode CompleteMain = new("COMPLETE_MAIN");

    public static readonly BitstreamMode Commentary = new("COMMENTARY");

    public static readonly BitstreamMode Dialogue = new("DIALOGUE");

    public static readonly BitstreamMode Emergency = new("EMERGENCY");

    public static readonly BitstreamMode HearingImpaired = new("HEARING_IMPAIRED");

    public static readonly BitstreamMode MusicAndEffects = new("MUSIC_AND_EFFECTS");

    public static readonly BitstreamMode VisuallyImpaired = new("VISUALLY_IMPAIRED");

    public static readonly BitstreamMode VoiceOver = new("VOICE_OVER");

    public TResult Match<TResult>(Func<TResult> onCompleteMain,
        Func<TResult> onCommentary,
        Func<TResult> onDialogue,
        Func<TResult> onEmergency,
        Func<TResult> onHearingImpaired,
        Func<TResult> onMusicAndEffects,
        Func<TResult> onVisuallyImpaired,
        Func<TResult> onVoiceOver,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CompleteMain => onCompleteMain(),
            _ when this == Commentary => onCommentary(),
            _ when this == Dialogue => onDialogue(),
            _ when this == Emergency => onEmergency(),
            _ when this == HearingImpaired => onHearingImpaired(),
            _ when this == MusicAndEffects => onMusicAndEffects(),
            _ when this == VisuallyImpaired => onVisuallyImpaired(),
            _ when this == VoiceOver => onVoiceOver(),
            _ => otherwise(Value)
        };

    public void Match(Action onCompleteMain,
        Action onCommentary,
        Action onDialogue,
        Action onEmergency,
        Action onHearingImpaired,
        Action onMusicAndEffects,
        Action onVisuallyImpaired,
        Action onVoiceOver,
        Action<string> otherwise)
    {
        if (this == CompleteMain) onCompleteMain();
        else if (this == Commentary) onCommentary();
        else if (this == Dialogue) onDialogue();
        else if (this == Emergency) onEmergency();
        else if (this == HearingImpaired) onHearingImpaired();
        else if (this == MusicAndEffects) onMusicAndEffects();
        else if (this == VisuallyImpaired) onVisuallyImpaired();
        else if (this == VoiceOver) onVoiceOver();
        else otherwise(Value);
    }
}
