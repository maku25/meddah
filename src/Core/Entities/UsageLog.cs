using Core.Enums;

namespace Core.Entities;

public class UsageLog
{
    public Guid Id { get; set; }
    public Guid? EpisodeId { get; set; }
    public Episode? Episode { get; set; }
    public Guid? ShotId { get; set; }
    public Shot? Shot { get; set; }
    public GenerationStep Step { get; set; }
    public string ProviderKey { get; set; } = "";
    public string ModelKey { get; set; } = "";
    public bool IsSimulation { get; set; }
    public string UnitType { get; set; } = "";
    public decimal UnitsConsumed { get; set; }
    public decimal UnitPriceSnapshotUsd { get; set; }
    public decimal EstimatedCostUsd { get; set; }
    public UsageStatus Status { get; set; }
    public bool IsRegeneration { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}