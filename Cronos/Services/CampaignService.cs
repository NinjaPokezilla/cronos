using Microsoft.EntityFrameworkCore;
using Cronos.Data;
using Cronos.Models;

namespace Cronos.Services;

/// <summary>
/// Serviço para gerenciar a campanha e operações gerais
/// </summary>
public class CampaignService
{
    private readonly CronosDbContext _context;

    public CampaignService(CronosDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtém ou cria a campanha principal
    /// </summary>
    public async Task<Campaign> GetOrCreateCampaignAsync()
    {
        var campaign = await _context.Campaigns
            .Include(c => c.Events)
            .Include(c => c.NPCs)
            .Include(c => c.DecisionNodes)
            .Include(c => c.SessionNotes)
            .FirstOrDefaultAsync();

        if (campaign == null)
        {
            campaign = new Campaign
            {
                Name = "Nova Campanha",
                Description = "Sua aventura começa aqui..."
            };
            _context.Campaigns.Add(campaign);
            await _context.SaveChangesAsync();
        }

        return campaign;
    }

    public async Task UpdateCampaignAsync(Campaign campaign)
    {
        campaign.UpdatedAt = DateTime.Now;
        _context.Campaigns.Update(campaign);
        await _context.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
