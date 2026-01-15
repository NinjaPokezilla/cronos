namespace Cronos.Models;

/// <summary>
/// Representa uma escolha disponível em um nó de decisão
/// </summary>
public class DecisionChoice
{
    public int Id { get; set; }
    public int DecisionNodeId { get; set; }
    
    /// <summary>
    /// Texto da escolha (ex: "Ajudar o comerciante")
    /// </summary>
    public string Text { get; set; } = string.Empty;
    
    /// <summary>
    /// Descrição detalhada ou consequências visíveis
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// Se a escolha está desbloqueada (requisitos atendidos)
    /// </summary>
    public bool IsUnlocked { get; set; } = true;
    
    /// <summary>
    /// Se os jogadores escolheram esta opção
    /// </summary>
    public bool WasChosen { get; set; }
    
    /// <summary>
    /// Ordem de exibição
    /// </summary>
    public int Order { get; set; }

    // Navigation properties
    public virtual DecisionNode? DecisionNode { get; set; }
    public virtual DecisionNode? ChildNode { get; set; }
    public virtual ICollection<ChoiceRequirement> Requirements { get; set; } = new List<ChoiceRequirement>();
    public virtual ICollection<ChoiceConsequence> Consequences { get; set; } = new List<ChoiceConsequence>();
}
