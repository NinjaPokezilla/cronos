namespace Cronos.Models;

/// <summary>
/// Representa uma conexão entre dois eventos (causa/efeito)
/// </summary>
public class EventConnection
{
    public int Id { get; set; }
    public int SourceEventId { get; set; }
    public int TargetEventId { get; set; }
    
    /// <summary>
    /// Tipo de conexão (ex: "causa", "consequência", "relacionado")
    /// </summary>
    public string ConnectionType { get; set; } = "causa";
    
    /// <summary>
    /// Descrição opcional da conexão
    /// </summary>
    public string? Description { get; set; }

    // Navigation properties
    public virtual TimelineEvent? SourceEvent { get; set; }
    public virtual TimelineEvent? TargetEvent { get; set; }
}
