namespace Cronos.Models;

/// <summary>
/// Representa uma campanha de RPG completa
/// </summary>
public class Campaign
{
    public int Id { get; set; }
    public string Name { get; set; } = "Nova Campanha";
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    // Navigation properties
    public virtual ICollection<TimelineEvent> Events { get; set; } = new List<TimelineEvent>();
    public virtual ICollection<NPC> NPCs { get; set; } = new List<NPC>();
    public virtual ICollection<DecisionNode> DecisionNodes { get; set; } = new List<DecisionNode>();
    public virtual ICollection<SessionNote> SessionNotes { get; set; } = new List<SessionNote>();
}
