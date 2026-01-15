using Microsoft.EntityFrameworkCore;
using Cronos.Data;
using Cronos.Models;

namespace Cronos.Services;

/// <summary>
/// Serviço para gerenciar sessões e notas
/// </summary>
public class SessionService
{
    private readonly CronosDbContext _context;

    public SessionService(CronosDbContext context)
    {
        _context = context;
    }

    public async Task<List<SessionNote>> GetSessionNotesAsync(int campaignId)
    {
        return await _context.SessionNotes
            .Where(n => n.CampaignId == campaignId)
            .OrderByDescending(n => n.SessionNumber)
            .ToListAsync();
    }

    public async Task<SessionNote> CreateSessionNoteAsync(int campaignId, int sessionNumber)
    {
        var note = new SessionNote
        {
            CampaignId = campaignId,
            SessionNumber = sessionNumber,
            SessionDate = DateTime.Now
        };
        _context.SessionNotes.Add(note);
        await _context.SaveChangesAsync();
        return note;
    }

    public async Task<SessionNote?> GetCurrentSessionAsync(int campaignId)
    {
        return await _context.SessionNotes
            .Where(n => n.CampaignId == campaignId)
            .OrderByDescending(n => n.SessionNumber)
            .FirstOrDefaultAsync();
    }

    public async Task<int> GetNextSessionNumberAsync(int campaignId)
    {
        var lastSession = await _context.SessionNotes
            .Where(n => n.CampaignId == campaignId)
            .OrderByDescending(n => n.SessionNumber)
            .FirstOrDefaultAsync();

        return (lastSession?.SessionNumber ?? 0) + 1;
    }

    public async Task UpdateSessionNoteAsync(SessionNote note)
    {
        _context.SessionNotes.Update(note);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteSessionNoteAsync(int noteId)
    {
        var note = await _context.SessionNotes.FindAsync(noteId);
        if (note != null)
        {
            _context.SessionNotes.Remove(note);
            await _context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// Obtém resumo das escolhas feitas para tracking visual
    /// </summary>
    public async Task<List<DecisionChoice>> GetChoicesMadeAsync(int campaignId)
    {
        return await _context.DecisionChoices
            .Include(c => c.DecisionNode)
            .Where(c => c.WasChosen && c.DecisionNode!.CampaignId == campaignId)
            .ToListAsync();
    }
}
