namespace Cronos.Models;

/// <summary>
/// Tipo de consequência de uma escolha
/// </summary>
public enum ConsequenceType
{
    /// <summary>
    /// Altera pontos de relacionamento com um NPC
    /// </summary>
    NPCPointsChange,
    
    /// <summary>
    /// Desbloqueia manualmente uma escolha
    /// </summary>
    UnlockChoice,
    
    /// <summary>
    /// Bloqueia manualmente uma escolha
    /// </summary>
    LockChoice,
    
    /// <summary>
    /// Efeito customizado (texto)
    /// </summary>
    Custom
}

/// <summary>
/// Representa uma consequência de fazer uma escolha
/// </summary>
public class ChoiceConsequence
{
    public int Id { get; set; }
    public int ChoiceId { get; set; }
    
    public ConsequenceType Type { get; set; }
    
    /// <summary>
    /// ID do NPC afetado (se Type = NPCPointsChange)
    /// </summary>
    public int? TargetNPCId { get; set; }
    
    /// <summary>
    /// Quantidade de pontos a adicionar/remover (pode ser negativo)
    /// </summary>
    public int? PointsChange { get; set; }
    
    /// <summary>
    /// ID da escolha a desbloquear/bloquear
    /// </summary>
    public int? AffectedChoiceId { get; set; }
    
    /// <summary>
    /// Descrição do efeito customizado
    /// </summary>
    public string? CustomEffect { get; set; }
    
    /// <summary>
    /// Se a consequência já foi aplicada
    /// </summary>
    public bool WasApplied { get; set; }

    // Navigation properties
    public virtual DecisionChoice? Choice { get; set; }
    public virtual NPC? TargetNPC { get; set; }
    public virtual DecisionChoice? AffectedChoice { get; set; }
}
