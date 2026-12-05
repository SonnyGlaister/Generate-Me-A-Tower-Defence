using System;
using System.Collections.Generic;
using UnityEngine;

public enum PerkState { Available, CantAfford, NeedsPrevious, Owned, Revoked, Locked, Hidden }

public class PerkManager : MonoBehaviour
{
    public static PerkManager Instance { get; private set; }

    [Tooltip("Can a perk the AI took be bought again? Perks in a locked branch never can.")]
    public bool canRebuyRevoked = true;

    public event Action<PerkDefinition> PerkBought;
    public event Action<PerkDefinition> PerkRevoked;
    public event Action<TowerDefinition> BranchLocked;
    public event Action StateChanged;

    public TowerDefinition[] Branches =>
        TowerPlacer.Instance != null && TowerPlacer.Instance.towers != null ? TowerPlacer.Instance.towers : new TowerDefinition[0];

    public int LostCount => revoked.Count;
    public int LockedCount => locked.Count;

    // The branch a full meter would lock right now
    public TowerDefinition NextBranchToLock => PickBranch(owned, false);

    private readonly HashSet<PerkDefinition> owned = new();
    private readonly HashSet<PerkDefinition> revoked = new();
    private readonly HashSet<TowerDefinition> locked = new();

    private GameController gc;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        gc = GameController.Instance;
        gc.SkillPointsChanged += OnSkillPointsChanged;
        gc.PressureStageReached += OnPressureStage;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (gc == null) return;
        gc.SkillPointsChanged -= OnSkillPointsChanged;
        gc.PressureStageReached -= OnPressureStage;
    }

    private void OnSkillPointsChanged(int _) => StateChanged?.Invoke();

    public bool IsOwned(PerkDefinition perk) => owned.Contains(perk);
    public bool IsLocked(TowerDefinition tower) => tower != null && locked.Contains(tower);
    public bool WasTaken(PerkDefinition perk) => revoked.Contains(perk);

    // Tier upgrades are never taken, so an unlocked tier never relocks
    private static bool CanTake(PerkDefinition perk) => perk != null && perk.unlocksTier <= 0;

    public PerkState GetState(TowerDefinition tower, int index)
    {
        if (index < 0) return PerkState.Owned;
        if (index >= tower.perks.Length) return PerkState.Hidden;

        PerkDefinition perk = tower.perks[index];
        if (owned.Contains(perk)) return PerkState.Owned; // before Locked: a locked branch keeps its perks
        if (locked.Contains(tower)) return PerkState.Locked;
        if (revoked.Contains(perk) && !canRebuyRevoked) return PerkState.Revoked;
        if (index > 0 && !owned.Contains(tower.perks[index - 1])) return PerkState.NeedsPrevious;
        return gc.CanAfford(perk.cost) ? PerkState.Available : PerkState.CantAfford;
    }

    public bool TryBuy(TowerDefinition tower, int index)
    {
        if (GetState(tower, index) != PerkState.Available) return false;
        PerkDefinition perk = tower.perks[index];
        if (!gc.Purchase(perk.cost)) return false;

        owned.Add(perk);
        revoked.Remove(perk);
        if (perk.unlocksTier > 0) AnnounceTier(tower);

        RefreshAll();
        PerkBought?.Invoke(perk);
        return true;
    }

    // AI pressure
    private void OnPressureStage(PressureStage stage)
    {
        // Separate effects. Lock first, so it hits the branch the meter previewed.
        if (stage.locksBranch) LockBranch(NextBranchToLock);
        if (stage.perksLost > 0) LosePerks(stage.perksLost);
    }

    // What the next perk(s) losses would take, without taking them
    public List<PerkDefinition> PreviewLosses(int count)
    {
        HashSet<PerkDefinition> have = new(owned);
        List<PerkDefinition> result = new();
        for (int i = 0; i < count; i++)
        {
            PerkDefinition perk = DeepestTakeable(PickBranch(have, true), have);
            if (perk == null) break;
            result.Add(perk);
            have.Remove(perk); // the next pick re-checks which branch is now most invested
        }
        return result;
    }

    public void LosePerks(int count)
    {
        foreach (PerkDefinition perk in PreviewLosses(count))
            Revoke(perk);
    }

    // Stops perk purchases only; owned perks are kept and towers can still be built
    public void LockBranch(TowerDefinition tower)
    {
        if (tower == null || locked.Contains(tower)) return;
        locked.Add(tower);
        gc.Stats.branchesLocked++;
        gc.ShowMessage(string.Format(GameStrings.Current.branchLockedFormat, tower.displayName), MessageType.Danger);

        BranchLocked?.Invoke(tower);
        StateChanged?.Invoke();
    }

    private void Revoke(PerkDefinition perk)
    {
        owned.Remove(perk);
        revoked.Add(perk);
        gc.Stats.perksLost++;

        gc.ShowMessage(string.Format(GameStrings.Current.perkTakenFormat, perk.displayName), MessageType.Danger);

        PerkRevoked?.Invoke(perk);
        RefreshAll();
    }

    // Most owned perks wins; ties go to the branch with more towers on the map, then to the earlier branch.
    private TowerDefinition PickBranch(ICollection<PerkDefinition> have, bool needsPerks)
    {
        TowerDefinition best = null;
        int bestPerks = -1, bestTowers = -1;

        foreach (TowerDefinition tower in Branches)
        {
            if (tower == null || tower.perks.Length == 0) continue;
            if (!needsPerks && locked.Contains(tower)) continue;

            int perks = CountOwned(tower, have, needsPerks);
            if (needsPerks && perks == 0) continue;
            int towers = TowerPlacer.Instance != null ? TowerPlacer.Instance.PlacedCount(tower) : 0;

            if (perks > bestPerks || (perks == bestPerks && towers > bestTowers))
            {
                best = tower;
                bestPerks = perks;
                bestTowers = towers;
            }
        }
        return best;
    }

    private static int CountOwned(TowerDefinition tower, ICollection<PerkDefinition> have, bool takeableOnly)
    {
        int n = 0;
        foreach (PerkDefinition p in tower.perks)
            if (p != null && have.Contains(p) && (!takeableOnly || CanTake(p))) n++;
        return n;
    }

    private static PerkDefinition DeepestTakeable(TowerDefinition tower, ICollection<PerkDefinition> have)
    {
        if (tower == null) return null;
        for (int i = tower.perks.Length - 1; i >= 0; i--)
            if (CanTake(tower.perks[i]) && have.Contains(tower.perks[i])) return tower.perks[i];
        return null;
    }

    private void AnnounceTier(TowerDefinition tower)
    {
        string tierName = tower.GetTier(TierOf(tower)).name;
        gc.ShowMessage(string.Format(GameStrings.Current.tierUpFormat, tower.displayName, tierName), MessageType.Success);
    }

    private void RefreshAll()
    {
        foreach (TowerController t in TowerController.Towers) t.Refresh();
        StateChanged?.Invoke();
    }

    public TowerDefinition BranchOf(PerkDefinition perk)
    {
        foreach (TowerDefinition t in Branches)
            if (t != null && Array.IndexOf(t.perks, perk) >= 0) return t;
        return null;
    }

    public int TierOf(TowerDefinition tower)
    {
        int tier = 1;
        foreach (PerkDefinition p in tower.perks)
            if (p != null && owned.Contains(p)) tier = Mathf.Max(tier, p.unlocksTier);
        return Mathf.Min(tier, tower.MaxTier);
    }

    public TowerStats StatsFor(TowerDefinition tower, int tier)
    {
        TowerStats s = tower.GetTier(tier).stats.Copy();
        foreach (PerkDefinition p in tower.perks)
        {
            if (p == null || !owned.Contains(p)) continue;
            s.Add(p.bonus);
            s.cooldown *= p.cooldownMultiplier;
            s.range *= p.rangeMultiplier;
        }
        return s;
    }
}