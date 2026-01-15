using Microsoft.EntityFrameworkCore;
using Cronos.Data;
using Cronos.Models;

namespace Cronos.Services;

/// <summary>
/// Serviço para gerenciar eventos da timeline
/// </summary>
public class TimelineService
{
    private readonly CronosDbContext _context;

    public TimelineService(CronosDbContext context)
    {
        _context = context;
    }

    public async Task<List<TimelineEvent>> GetEventsAsync(int campaignId, bool includeSecrets = true)
    {
        var query = _context.TimelineEvents
            .Include(e => e.OutgoingConnections)
            .Include(e => e.IncomingConnections)
            .Where(e => e.CampaignId == campaignId);

        if (!includeSecrets)
        {
            query = query.Where(e => !e.IsSecret);
        }

        return await query.OrderBy(e => e.ChronologicalOrder).ToListAsync();
    }

    public async Task<TimelineEvent> CreateEventAsync(int campaignId, string title, string gameDate, int order)
    {
        var evt = new TimelineEvent
        {
            CampaignId = campaignId,
            Title = title,
            GameDate = gameDate,
            ChronologicalOrder = order
        };
        _context.TimelineEvents.Add(evt);
        await _context.SaveChangesAsync();
        return evt;
    }

    public async Task UpdateEventAsync(TimelineEvent evt)
    {
        _context.TimelineEvents.Update(evt);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteEventAsync(int eventId)
    {
        var evt = await _context.TimelineEvents.FindAsync(eventId);
        if (evt != null)
        {
            _context.TimelineEvents.Remove(evt);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<EventConnection> CreateConnectionAsync(int sourceId, int targetId, string type = "causa")
    {
        var conn = new EventConnection
        {
            SourceEventId = sourceId,
            TargetEventId = targetId,
            ConnectionType = type
        };
        _context.EventConnections.Add(conn);
        await _context.SaveChangesAsync();
        return conn;
    }

    public async Task DeleteConnectionAsync(int connectionId)
    {
        var conn = await _context.EventConnections.FindAsync(connectionId);
        if (conn != null)
        {
            _context.EventConnections.Remove(conn);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<EventConnection>> GetConnectionsAsync(int campaignId)
    {
        var eventIds = await _context.TimelineEvents
            .Where(e => e.CampaignId == campaignId)
            .Select(e => e.Id)
            .ToListAsync();

        return await _context.EventConnections
            .Where(c => eventIds.Contains(c.SourceEventId) || eventIds.Contains(c.TargetEventId))
            .ToListAsync();
    }
}
