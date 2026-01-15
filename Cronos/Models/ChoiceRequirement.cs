namespace Cronos.Models;

/// <summary>
/// Tipo de requisito para desbloquear uma escolha
/// </summary>
public enum RequirementType
{
    /// <summary>
    /// Requer pontos mínimos com um NPC específico
    /// </summary>
    NPCPoints,
    
    /// <summary>
    /// Requer que outra escolha tenha sido feita
    /// </summary>
    ChoiceMade,
    
    /// <summary>
    /// Condição customizada (texto)
    /// </summary>
    Custom
}

/// <summary>
/// Representa um requisito para desbloquear uma escolha
/// </summary>
public class ChoiceRequirement
{
    public int Id { get; set; }
    public int ChoiceId { get; set; }
    
    public RequirementType Type { get; set; }
    
    /// <summary>
    /// ID do NPC (se Type = NPCPoints)
    /// </summary>
    public int? TargetNPCId { get; set; }
    
    /// <summary>
    /// Pontos mínimos requeridos (se Type = NPCPoints)
    /// </summary>
    public int? RequiredPoints { get; set; }
    
    /// <summary>
    /// ID da escolha que precisa ter sido feita (se Type = ChoiceMade)
    /// </summary>
    public int? RequiredChoiceId { get; set; }
    
    /// <summary>
    /// Descrição do requisito customizado (se Type = Custom)
    /// </summary>
    public string? CustomCondition { get; set; }
    
    /// <summary>
    /// Se o requisito foi atendido (calculado manualmente)
    /// </summary>
    public bool IsMet { get; set; }

    // Navigation properties
    public virtual DecisionChoice? Choice { get; set; }
    public virtual NPC? TargetNPC { get; set; }
    public virtual DecisionChoice? RequiredChoice { get; set; }
}
