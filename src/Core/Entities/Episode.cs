using Core.Enums;

namespace Core.Entities;

public class Episode
{
    public Guid Id { get; set; }
    public EpisodeMode Mode { get; set; }
    public ExecutionMode ExecutionMode { get; set; } = ExecutionMode.Simulation;
    public QualityProfile QualityProfile { get; set; } = QualityProfile.Economy;
    public EpisodeStatus Status { get; set; } = EpisodeStatus.Draft;
    public string Title { get; set; } = "";
    public string IdeaPrompt { get; set; } = "";
    public string ContentLocale { get; set; } = "fr";
    public string AspectRatio { get; set; } = "9:16";
    public string HookText { get; set; } = "";
    public string CaptionText { get; set; } = "";
    public string HashtagsText { get; set; } = "";
    public string EpisodeSummary { get; set; } = "";
    public string PilotNotes { get; set; } = "";
    public string? BgMusicTrack { get; set; }
    public string? FinalVideoPath { get; set; }
    public string? SrtPath { get; set; }
    public Guid? UniverseId { get; set; }
    public Universe? Universe { get; set; }
    public int TargetDurationSec { get; set; } = 25;
    public bool IncludeSubtitles { get; set; } = true;
    public bool IsAssemblyStale { get; set; }
    public decimal InitialEstimatedCostUsd { get; set; }
    public decimal FinalEstimatedCostUsd { get; set; }
    public decimal? ActualBilledCostUsd { get; set; }
    public int? HumanMinutes { get; set; }
    public DateTime? PublishedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public List<Shot> Shots { get; set; } = new List<Shot>();
    public List<EpisodeCharacter> EpisodeCharacters { get; set; } = new List<EpisodeCharacter>();
}