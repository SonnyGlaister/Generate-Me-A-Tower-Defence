using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillLane : MonoBehaviour
{
    public Image accent;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI statusText;
    public Image border;
    public CanvasGroup group;
    [Tooltip("Nodes are positioned from this object's left-centre.")]
    public RectTransform nodesRoot;

    public TowerDefinition Tower { get; private set; }
    public RectTransform Rect => (RectTransform)transform;

    public void Setup(TowerDefinition tower)
    {
        Tower = tower;
        name = tower.displayName + "Lane";
        accent.color = tower.color;
        nameText.text = tower.displayName.ToUpperInvariant();
        nameText.color = tower.color;
    }

    public void Refresh(bool lockNext)
    {
        UITheme t = UITheme.Current;
        GameStrings s = GameStrings.Current;
        PerkManager pm = PerkManager.Instance;
        bool locked = pm.IsLocked(Tower);

        int owned = 0;
        foreach (PerkDefinition p in Tower.perks)
            if (p != null && pm.IsOwned(p)) owned++;

        statusText.text = locked ? s.branchLockedTag
                        : lockNext ? s.branchLockNextTag
                        : $"{owned} / {Tower.perks.Length}";
        statusText.color = locked || lockNext ? t.danger : t.textMuted;
        border.color = locked || lockNext ? t.danger : t.panelBorder;
        group.alpha = locked ? 0.65f : 1f;
    }
}
