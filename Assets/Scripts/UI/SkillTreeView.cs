using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI.Extensions;

public class SkillTreeView : MonoBehaviour
{
    [Header("References")]
    public RectTransform lanesParent;
    public SkillLane laneTemplate;
    public SkillNode nodeTemplate;
    [Tooltip("UILineRenderer with Relative Size OFF, Raycast Target OFF, anchor/pivot (0, 0.5) at (0, 0).")]
    public UILineRenderer linkTemplate;
    public SkillDetailPanel detail;

    [Header("Layout")]
    public float laneHeight = 160f;
    public float laneGap = 12f;
    public float firstColumnX = 64f;
    public float columnWidth = 128f;

    private class Link
    {
        public TowerDefinition tower;
        public PerkDefinition from, to;
        public UILineRenderer line;
    }

    private readonly List<SkillLane> lanes = new();
    private readonly List<SkillNode> nodes = new();
    private readonly List<Link> links = new();
    private readonly HashSet<PerkDefinition> atRisk = new();

    private GameController gc;
    private PerkManager pm;
    private SkillNode selected;
    private bool dirty = true;

    private void Start()
    {
        gc = GameController.Instance;
        pm = PerkManager.Instance;
        laneTemplate.gameObject.SetActive(false);
        nodeTemplate.gameObject.SetActive(false);
        linkTemplate.gameObject.SetActive(false);

        foreach (TowerDefinition tower in pm.Branches)
            if (tower != null && tower.perks.Length > 0) BuildLane(tower);

        if (nodes.Count > 0) Select(nodes[0]);
        pm.StateChanged += MarkDirty;
        pm.BranchLocked += OnBranchLocked;
        gc.PressureAdded += OnPressure;
        gc.PressureReset += MarkDirty;
    }

    private void OnDestroy()
    {
        if (pm != null)
        {
            pm.StateChanged -= MarkDirty;
            pm.BranchLocked -= OnBranchLocked;
        }
        if (gc != null)
        {
            gc.PressureAdded -= OnPressure;
            gc.PressureReset -= MarkDirty;
        }
    }

    private void MarkDirty() => dirty = true;
    private void OnPressure(float _) => dirty = true;
    private void OnBranchLocked(TowerDefinition _) => dirty = true;

    private void LateUpdate()
    {
        if (!dirty) return;
        dirty = false;
        Refresh();
    }

    private void BuildLane(TowerDefinition tower)
    {
        SkillLane lane = Instantiate(laneTemplate, lanesParent);
        lane.gameObject.SetActive(true);
        lane.Setup(tower);
        lane.Rect.sizeDelta = new Vector2(lane.Rect.sizeDelta.x, laneHeight);
        lane.Rect.anchoredPosition = new Vector2(0f, -lanes.Count * (laneHeight + laneGap));
        lanes.Add(lane);

        List<(int index, Vector2 pos)> placed = new();
        PerkDefinition prevPerk = null;
        Vector2? prevPos = null;
        for (int i = 0; i < tower.perks.Length; i++)
        {
            PerkDefinition perk = tower.perks[i];
            if (perk == null) continue;

            Vector2 pos = new Vector2(firstColumnX + placed.Count * columnWidth, 0f);
            placed.Add((i, pos));
            if (prevPerk != null && prevPos.HasValue)
                AddLink(lane, tower, prevPerk, perk, prevPos.Value, pos);

            prevPerk = perk;
            prevPos = pos;
        }

        foreach (var (index, pos) in placed)
        {
            SkillNode node = Instantiate(nodeTemplate, lane.nodesRoot);
            node.gameObject.SetActive(true);
            node.Setup(this, tower, index);
            node.Rect.anchorMin = node.Rect.anchorMax = new Vector2(0f, 0.5f);
            node.Rect.anchoredPosition = pos;
            nodes.Add(node);
        }
    }

    private void AddLink(SkillLane lane, TowerDefinition tower, PerkDefinition from, PerkDefinition to, Vector2 a, Vector2 b)
    {
        UILineRenderer line = Instantiate(linkTemplate, lane.nodesRoot);
        line.gameObject.SetActive(true);
        float midX = (a.x + b.x) * 0.5f;
        line.Points = Mathf.Approximately(a.y, b.y)
            ? new[] { a, b }
            : new[] { a, new Vector2(midX, a.y), new Vector2(midX, b.y), b };

        links.Add(new Link { tower = tower, from = from, to = to, line = line });
    }

    public void Select(SkillNode node)
    {
        selected = node;
        MarkDirty();
    }

    public void Buy(SkillNode node)
    {
        Select(node);
        if (pm.TryBuy(node.Tower, node.Index)) node.PlayBought();
    }

    private void Refresh()
    {
        UITheme t = UITheme.Current;
        PressureStage next = gc.NextStage;

        atRisk.Clear();
        if (next != null) atRisk.UnionWith(pm.PreviewLosses(next.perksLost));
        TowerDefinition lockNext = next != null && next.locksBranch ? pm.NextBranchToLock : null;

        foreach (SkillLane lane in lanes) lane.Refresh(lane.Tower == lockNext);
        foreach (SkillNode node in nodes) node.Refresh(node == selected, atRisk.Contains(node.Perk));

        foreach (Link link in links)
        {
            bool from = pm.IsOwned(link.from), to = pm.IsOwned(link.to);
            link.line.color = from && to ? link.tower.color
                            : from && !pm.IsLocked(link.tower) ? Color.Lerp(t.panelBorder, link.tower.color, 0.5f)
                            : t.panelBorder;
        }

        if (selected != null) detail.Show(this, selected, atRisk.Contains(selected.Perk));
    }
}
