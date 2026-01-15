namespace Cronos.Models;

/// <summary>
/// Representa um evento na timeline cronológica do mundo
/// </summary>
public class TimelineEvent
{
    public int Id { get; set; }
    public int CampaignId { get; set; }
    
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    
    /// <summary>
    /// Data no mundo do jogo (ex: "Ano 1523, Mês das Chamas")
    /// </summary>
    public string GameDate { get; set; } = string.Empty;
    
    /// <summary>
    /// Era ou período no mundo (ex: "Era das Trevas", "Primeira Era")
    /// </summary>
    public string? Era { get; set; }
    
    /// <summary>
    /// Ordem numérica para ordenação cronológica
    /// </summary>
    public int ChronologicalOrder { get; set; }
    
    /// <summary>
    /// Se true, este evento fica oculto no modo apresentação
    /// </summary>
    public bool IsSecret { get; set; }
    
    /// <summary>
    /// Cor do evento na timeline (hex)
    /// </summary>
    public string Color { get; set; } = "#4A90D9";

    // Navigation properties
    public virtual Campaign? Campaign { get; set; }
    public virtual ICollection<EventConnection> OutgoingConnections { get; set; } = new List<EventConnection>();
    public virtual ICollection<EventConnection> IncomingConnections { get; set; } = new List<EventConnection>();
}
