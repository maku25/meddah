using Core.Enums;

namespace Core.Entities;

public class Shot
{
    public Guid Id { get; set; }
    public Guid EpisodeId { get; set; }
    public Episode Episode { get; set; } = null!;
    public Guid? CharacterId { get; set; }
    public Character? Character { get; set; }
    public int OrderIndex { get; set; }
    public int DurationSec { get; set; }
    public string DialogueText { get; set; } = "";
    public string VisualPrompt { get; set; } = "";
    public VisualType VisualType { get; set; } = VisualType.AnimatedImage;
    public string? ImagePath { get; set; }
    public string? VideoClipPath { get; set; }
    public string? AudioPath { get; set; }
    public MediaStatus ImageStatus { get; set; } = MediaStatus.Pending;
    public MediaStatus VideoStatus { get; set; } = MediaStatus.Pending;
    public MediaStatus VoiceStatus { get; set; } = MediaStatus.Pending;
    public string? LastErrorCode { get; set; }
    public string? LastErrorMessage { get; set; }
    public int AttemptCount { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}