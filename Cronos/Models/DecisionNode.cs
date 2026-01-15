namespace Cronos.Models;

/// <summary>
/// Representa um nó na árvore de decisões (um ponto de escolha)
/// </summary>
public class DecisionNode
{
    public int Id { get; set; }
    public int CampaignId { get; set; }
    
    /// <summary>
    /// ID da escolha que leva a este nó (null se for nó raiz)
    /// </summary>
    public int? ParentChoiceId { get; set; }
    
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    
    /// <summary>
    /// Tipo de nó para visualização (ex: "decisao", "evento", "final")
    /// </summary>
    public string NodeType { get; set; } = "decisao";
    
    /// <summary>
    /// Se true, este é um nó final (fim de caminho)
    /// </summary>
    public bool IsEndNode { get; set; }
    
    /// <summary>
    /// Posição X para layout visual (horizontal = progresso)
    /// </summary>
    public double PositionX { get; set; }
    
    /// <summary>
    /// Posição Y para layout visual (vertical = ramificações)
    /// </summary>
    public double PositionY { get; set; }
    
    /// <summary>
    /// Cor do nó na visualização (hex)
    /// </summary>
    public string Color { get; set; } = "#4A90D9";

    // Navigation properties
    public virtual Campaign? Campaign { get; set; }
    public virtual DecisionChoice? ParentChoice { get; set; }
    public virtual ICollection<DecisionChoice> Choices { get; set; } = new List<DecisionChoice>();
}
