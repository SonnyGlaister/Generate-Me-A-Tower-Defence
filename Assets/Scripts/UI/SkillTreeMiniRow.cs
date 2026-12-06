using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillTreeMiniRow : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public Transform pipsParent;
    public Image pipTemplate;
    public Image lockIcon;
    public GameObject nextTag;
    public TextMeshProUGUI nextTagText;
    public CanvasGroup group;

    public TowerDefinition Tower { get; private set; }

    private readonly List<Image> pips = new();

    public void Setup(TowerDefinition t)
    {
        Tower = t;
        name = t.displayName + "Row";
        nameText.text = t.displayName.ToUpperInvariant();
        nameText.color = t.color;
        if (nextTagText != null) nextTagText.text = GameStrings.Current.branchNextTag;

        pipTemplate.gameObject.SetActive(false);
        foreach (PerkDefinition _ in t.perks)
        {
            Image pip = Instantiate(pipTemplate, pipsParent);
            pip.gameObject.SetActive(true);
            pips.Add(pip);
        }
    }

    public int Refresh(bool locksNext)
    {
        UITheme t = UITheme.Current;
        PerkManager pm = PerkManager.Instance;
        bool locked = pm.IsLocked(Tower);
        int available = 0;

        lockIcon.enabled = locked;
        lockIcon.color = t.danger;
        nextTag.SetActive(locksNext && !locked);
        if (group != null) group.alpha = locked ? 0.6f : 1f;

        for (int i = 0; i < pips.Count; i++)
        {
            PerkDefinition perk = Tower.perks[i];
            if (perk == null)
            {
                pips[i].gameObject.SetActive(false);
                continue;
            }

            PerkState state = pm.GetState(Tower, i);
            if (state == PerkState.Available) available++;
            pips[i].color = state == PerkState.Owned ? Tower.color
                          : state == PerkState.Available ? t.skillPoints
                          : pm.WasTaken(perk) ? t.danger
                          : t.panelBorder;
        }
        return available;
    }
}
