using Microsoft.EntityFrameworkCore;
using Cronos.Data;
using Cronos.Models;

namespace Cronos.Services;

/// <summary>
/// Serviço para gerenciar NPCs e relacionamentos
/// </summary>
public class NPCService
{
    private readonly CronosDbContext _context;

    public NPCService(CronosDbContext context)
    {
        _context = context;
    }

    public async Task<List<NPC>> GetNPCsAsync(int campaignId)
    {
        return await _context.NPCs
            .Where(n => n.CampaignId == campaignId)
            .OrderBy(n => n.Name)
            .ToListAsync();
    }

    public async Task<NPC?> GetNPCAsync(int npcId)
    {
        return await _context.NPCs.FindAsync(npcId);
    }

    public async Task<NPC> CreateNPCAsync(int campaignId, string name)
    {
        var npc = new NPC
        {
            CampaignId = campaignId,
            Name = name
        };
        _context.NPCs.Add(npc);
        await _context.SaveChangesAsync();
        return npc;
    }

    public async Task UpdateNPCAsync(NPC npc)
    {
        _context.NPCs.Update(npc);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteNPCAsync(int npcId)
    {
        var npc = await _context.NPCs.FindAsync(npcId);
        if (npc != null)
        {
            _context.NPCs.Remove(npc);
            await _context.SaveChangesAsync();
        }
    }

    public async Task AddPointsAsync(int npcId, int points)
    {
        var npc = await _context.NPCs.FindAsync(npcId);
        if (npc != null)
        {
            npc.RelationshipPoints += points;
            await _context.SaveChangesAsync();
        }
    }

    public async Task SetPointsAsync(int npcId, int points)
    {
        var npc = await _context.NPCs.FindAsync(npcId);
        if (npc != null)
        {
            npc.RelationshipPoints = points;
            await _context.SaveChangesAsync();
        }
    }
}
