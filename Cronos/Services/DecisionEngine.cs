using Microsoft.EntityFrameworkCore;
using Cronos.Data;
using Cronos.Models;

namespace Cronos.Services;

/// <summary>
/// Motor de decisões - avalia requisitos e aplica consequências
/// </summary>
public class DecisionEngine
{
    private readonly CronosDbContext _context;

    public DecisionEngine(CronosDbContext context)
    {
        _context = context;
    }

    public async Task<List<DecisionNode>> GetNodesAsync(int campaignId)
    {
        return await _context.DecisionNodes
            .Include(n => n.Choices)
                .ThenInclude(c => c.Requirements)
            .Include(n => n.Choices)
                .ThenInclude(c => c.Consequences)
            .Where(n => n.CampaignId == campaignId)
            .ToListAsync();
    }

    public async Task<DecisionNode?> GetNodeAsync(int nodeId)
    {
        return await _context.DecisionNodes
            .Include(n => n.Choices)
                .ThenInclude(c => c.Requirements)
            .Include(n => n.Choices)
                .ThenInclude(c => c.Consequences)
            .FirstOrDefaultAsync(n => n.Id == nodeId);
    }

    public async Task<DecisionNode> CreateNodeAsync(int campaignId, string title, int? parentChoiceId = null)
    {
        var node = new DecisionNode
        {
            CampaignId = campaignId,
            Title = title,
            ParentChoiceId = parentChoiceId
        };
        _context.DecisionNodes.Add(node);
        await _context.SaveChangesAsync();
        return node;
    }

    public async Task<DecisionChoice> AddChoiceAsync(int nodeId, string text)
    {
        var choice = new DecisionChoice
        {
            DecisionNodeId = nodeId,
            Text = text
        };
        _context.DecisionChoices.Add(choice);
        await _context.SaveChangesAsync();
        return choice;
    }

    public async Task AddRequirementAsync(int choiceId, RequirementType type, int? npcId = null, int? requiredPoints = null, string? customCondition = null)
    {
        var req = new ChoiceRequirement
        {
            ChoiceId = choiceId,
            Type = type,
            TargetNPCId = npcId,
            RequiredPoints = requiredPoints,
            CustomCondition = customCondition
        };
        _context.ChoiceRequirements.Add(req);
        await _context.SaveChangesAsync();
    }

    public async Task AddConsequenceAsync(int choiceId, ConsequenceType type, int? npcId = null, int? pointsChange = null, string? customEffect = null)
    {
        var consequence = new ChoiceConsequence
        {
            ChoiceId = choiceId,
            Type = type,
            TargetNPCId = npcId,
            PointsChange = pointsChange,
            CustomEffect = customEffect
        };
        _context.ChoiceConsequences.Add(consequence);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Avalia todos os requisitos e atualiza o status de desbloqueio das escolhas
    /// </summary>
    public async Task EvaluateAllRequirementsAsync(int campaignId)
    {
        var npcs = await _context.NPCs
            .Where(n => n.CampaignId == campaignId)
            .ToDictionaryAsync(n => n.Id, n => n.RelationshipPoints);

        var choicesMadeList = await _context.DecisionChoices
            .Where(c => c.WasChosen)
            .Select(c => c.Id)
            .ToListAsync();
        var choicesMade = new HashSet<int>(choicesMadeList);

        var choices = await _context.DecisionChoices
            .Include(c => c.Requirements)
            .Include(c => c.DecisionNode)
            .Where(c => c.DecisionNode!.CampaignId == campaignId)
            .ToListAsync();

        foreach (var choice in choices)
        {
            bool allMet = true;
            foreach (var req in choice.Requirements)
            {
                bool met = req.Type switch
                {
                    RequirementType.NPCPoints => 
                        req.TargetNPCId.HasValue && 
                        npcs.TryGetValue(req.TargetNPCId.Value, out var points) && 
                        points >= (req.RequiredPoints ?? 0),
                    
                    RequirementType.ChoiceMade => 
                        req.RequiredChoiceId.HasValue && 
                        choicesMade.Contains(req.RequiredChoiceId.Value),
                    
                    RequirementType.Custom => 
                        req.IsMet, // Requisitos customizados devem ser marcados manualmente
                    
                    _ => true
                };

                req.IsMet = met;
                if (!met) allMet = false;
            }

            choice.IsUnlocked = choice.Requirements.Count == 0 || allMet;
        }

        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Marca uma escolha como feita e aplica suas consequências
    /// </summary>
    public async Task MakeChoiceAsync(int choiceId)
    {
        var choice = await _context.DecisionChoices
            .Include(c => c.Consequences)
            .FirstOrDefaultAsync(c => c.Id == choiceId);

        if (choice == null || !choice.IsUnlocked) return;

        choice.WasChosen = true;

        foreach (var consequence in choice.Consequences.Where(c => !c.WasApplied))
        {
            switch (consequence.Type)
            {
                case ConsequenceType.NPCPointsChange:
                    if (consequence.TargetNPCId.HasValue && consequence.PointsChange.HasValue)
                    {
                        var npc = await _context.NPCs.FindAsync(consequence.TargetNPCId.Value);
                        if (npc != null)
                        {
                            npc.RelationshipPoints += consequence.PointsChange.Value;
                        }
                    }
                    break;

                case ConsequenceType.UnlockChoice:
                    if (consequence.AffectedChoiceId.HasValue)
                    {
                        var affectedChoice = await _context.DecisionChoices.FindAsync(consequence.AffectedChoiceId.Value);
                        if (affectedChoice != null)
                        {
                            affectedChoice.IsUnlocked = true;
                        }
                    }
                    break;

                case ConsequenceType.LockChoice:
                    if (consequence.AffectedChoiceId.HasValue)
                    {
                        var affectedChoice = await _context.DecisionChoices.FindAsync(consequence.AffectedChoiceId.Value);
                        if (affectedChoice != null)
                        {
                            affectedChoice.IsUnlocked = false;
                        }
                    }
                    break;
            }

            consequence.WasApplied = true;
        }

        await _context.SaveChangesAsync();
    }

    public async Task UpdateNodeAsync(DecisionNode node)
    {
        _context.DecisionNodes.Update(node);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteNodeAsync(int nodeId)
    {
        var node = await _context.DecisionNodes.FindAsync(nodeId);
        if (node != null)
        {
            _context.DecisionNodes.Remove(node);
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeleteChoiceAsync(int choiceId)
    {
        var choice = await _context.DecisionChoices.FindAsync(choiceId);
        if (choice != null)
        {
            _context.DecisionChoices.Remove(choice);
            await _context.SaveChangesAsync();
        }
    }
}
