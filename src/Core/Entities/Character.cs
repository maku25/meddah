namespace Core.Entities;

public class Character
{
    public Guid Id { get; set; }
    public Guid UniverseId { get; set; }
    public Universe Universe { get; set; } = null!;
    public string Name { get; set; } = "";
    public string Role { get; set; } = "";
    public string FixedVisualDesc { get; set; } = "";
    public string Personality { get; set; } = "";
    public string? VoiceProviderKey { get; set; }
    public string? VoiceId { get; set; }
    public string? ReferenceImagePath { get; set; }
    public bool IsArchived { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}