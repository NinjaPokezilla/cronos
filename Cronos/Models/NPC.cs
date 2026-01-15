namespace Cronos.Models;

/// <summary>
/// Representa um NPC com sistema de relacionamento
/// </summary>
public class NPC
{
    public int Id { get; set; }
    public int CampaignId { get; set; }
    
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    
    /// <summary>
    /// Caminho para imagem do NPC (opcional)
    /// </summary>
    public string? ImagePath { get; set; }
    
    /// <summary>
    /// Facção ou grupo do NPC (ex: "Reino do Norte", "Guilda dos Ladrões")
    /// </summary>
    public string? Faction { get; set; }
    
    /// <summary>
    /// Pontos de relacionamento atuais com os jogadores
    /// </summary>
    public int RelationshipPoints { get; set; } = 0;
    
    /// <summary>
    /// Nível de relacionamento calculado (Inimigo, Neutro, Amigável, Aliado)
    /// </summary>
    public string RelationshipLevel => RelationshipPoints switch
    {
        < -50 => "Inimigo",
        < -20 => "Hostil",
        < 20 => "Neutro",
        < 50 => "Amigável",
        < 80 => "Aliado",
        _ => "Devoto"
    };

    // Navigation properties
    public virtual Campaign? Campaign { get; set; }
    public virtual ICollection<ChoiceRequirement> Requirements { get; set; } = new List<ChoiceRequirement>();
    public virtual ICollection<ChoiceConsequence> Consequences { get; set; } = new List<ChoiceConsequence>();
}
