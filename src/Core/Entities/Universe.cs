namespace Core.Entities;

public class Universe
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string VisualStyle { get; set; } = "";
    public string ToneRules { get; set; } = "";
    public string DefaultAspectRatio { get; set; } = "9:16";
    public int DefaultDurationSec { get; set; } = 25;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public List<Character> Characters { get; set; } = new List<Character>();
}