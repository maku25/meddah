namespace Core.Entities;

public class EpisodeCharacter
{
    public Guid EpisodeId { get; set; }
    public Episode Episode { get; set; } = null!;
    public Guid CharacterId { get; set; }
    public Character Character { get; set; } = null!;
}