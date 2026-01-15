using Microsoft.EntityFrameworkCore;
using Cronos.Models;
using System.IO;

namespace Cronos.Data;

public class CronosDbContext : DbContext
{
    public DbSet<Campaign> Campaigns => Set<Campaign>();
    public DbSet<TimelineEvent> TimelineEvents => Set<TimelineEvent>();
    public DbSet<EventConnection> EventConnections => Set<EventConnection>();
    public DbSet<NPC> NPCs => Set<NPC>();
    public DbSet<DecisionNode> DecisionNodes => Set<DecisionNode>();
    public DbSet<DecisionChoice> DecisionChoices => Set<DecisionChoice>();
    public DbSet<ChoiceRequirement> ChoiceRequirements => Set<ChoiceRequirement>();
    public DbSet<ChoiceConsequence> ChoiceConsequences => Set<ChoiceConsequence>();
    public DbSet<SessionNote> SessionNotes => Set<SessionNote>();

    private readonly string _dbPath;

    public CronosDbContext()
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var folder = Path.Combine(appData, "Cronos");
        Directory.CreateDirectory(folder);
        _dbPath = Path.Combine(folder, "cronos.db");
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite($"Data Source={_dbPath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Campaign
        modelBuilder.Entity<Campaign>()
            .HasMany(c => c.Events)
            .WithOne(e => e.Campaign)
            .HasForeignKey(e => e.CampaignId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Campaign>()
            .HasMany(c => c.NPCs)
            .WithOne(n => n.Campaign)
            .HasForeignKey(n => n.CampaignId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Campaign>()
            .HasMany(c => c.DecisionNodes)
            .WithOne(d => d.Campaign)
            .HasForeignKey(d => d.CampaignId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Campaign>()
            .HasMany(c => c.SessionNotes)
            .WithOne(s => s.Campaign)
            .HasForeignKey(s => s.CampaignId)
            .OnDelete(DeleteBehavior.Cascade);

        // EventConnection - Source/Target
        modelBuilder.Entity<EventConnection>()
            .HasOne(ec => ec.SourceEvent)
            .WithMany(e => e.OutgoingConnections)
            .HasForeignKey(ec => ec.SourceEventId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<EventConnection>()
            .HasOne(ec => ec.TargetEvent)
            .WithMany(e => e.IncomingConnections)
            .HasForeignKey(ec => ec.TargetEventId)
            .OnDelete(DeleteBehavior.Restrict);

        // DecisionNode - ParentChoice relation
        modelBuilder.Entity<DecisionNode>()
            .HasOne(d => d.ParentChoice)
            .WithOne(c => c.ChildNode)
            .HasForeignKey<DecisionNode>(d => d.ParentChoiceId)
            .OnDelete(DeleteBehavior.SetNull);

        // DecisionChoice - DecisionNode
        modelBuilder.Entity<DecisionChoice>()
            .HasOne(c => c.DecisionNode)
            .WithMany(d => d.Choices)
            .HasForeignKey(c => c.DecisionNodeId)
            .OnDelete(DeleteBehavior.Cascade);

        // ChoiceRequirement
        modelBuilder.Entity<ChoiceRequirement>()
            .HasOne(r => r.Choice)
            .WithMany(c => c.Requirements)
            .HasForeignKey(r => r.ChoiceId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ChoiceRequirement>()
            .HasOne(r => r.TargetNPC)
            .WithMany(n => n.Requirements)
            .HasForeignKey(r => r.TargetNPCId)
            .OnDelete(DeleteBehavior.SetNull);

        // ChoiceConsequence
        modelBuilder.Entity<ChoiceConsequence>()
            .HasOne(c => c.Choice)
            .WithMany(ch => ch.Consequences)
            .HasForeignKey(c => c.ChoiceId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ChoiceConsequence>()
            .HasOne(c => c.TargetNPC)
            .WithMany(n => n.Consequences)
            .HasForeignKey(c => c.TargetNPCId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
