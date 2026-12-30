using Core.Enums;

namespace Core.Entities;

public class RenderJob
{
    public Guid Id { get; set; }
    public Guid EpisodeId { get; set; }
    public Episode Episode { get; set; } = null!;
    public Guid? ShotId { get; set; }
    public Shot? Shot { get; set; }
    public RenderJobType JobType { get; set; }
    public RenderJobStatus Status { get; set; } = RenderJobStatus.Pending;
    public int Attempts { get; set; }
    public int MaxAttempts { get; set; } = 2;
    public string? ErrorCode { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime? LockedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? FinishedAt { get; set; }
}