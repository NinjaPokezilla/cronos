namespace Cronos.Models;

/// <summary>
/// Representa uma nota feita durante uma sessão
/// </summary>
public class SessionNote
{
    public int Id { get; set; }
    public int CampaignId { get; set; }
    
    /// <summary>
    /// Número da sessão (ex: 1, 2, 3...)
    /// </summary>
    public int SessionNumber { get; set; }
    
    /// <summary>
    /// Data real da sessão
    /// </summary>
    public DateTime SessionDate { get; set; } = DateTime.Now;
    
    /// <summary>
    /// Título ou resumo da sessão
    /// </summary>
    public string? Title { get; set; }
    
    /// <summary>
    /// Notas completas da sessão
    /// </summary>
    public string Content { get; set; } = string.Empty;
    
    /// <summary>
    /// IDs das escolhas feitas nesta sessão (JSON array)
    /// </summary>
    public string? ChoicesMadeJson { get; set; }

    // Navigation properties
    public virtual Campaign? Campaign { get; set; }
}
