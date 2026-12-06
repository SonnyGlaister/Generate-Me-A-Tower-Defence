using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillDetailPanel : MonoBehaviour
{
    public Image accent;
    public IconSlot icon;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI branchText;
    public TextMeshProUGUI bodyText;
    public TextMeshProUGUI statusText;
    public TextMeshProUGUI costText;
    public Button buyButton;
    public Image buyBackground;
    public TextMeshProUGUI buyLabel;

    private SkillTreeView view;
    private SkillNode node;

    private void Awake() => buyButton.onClick.AddListener(() =>
    {
        if (view != null && node != null) view.Buy(node);
    });

    public void Show(SkillTreeView v, SkillNode n, bool atRisk)
    {
        view = v;
        node = n;

        UITheme t = UITheme.Current;
        GameStrings s = GameStrings.Current;
        PerkManager pm = PerkManager.Instance;
        PerkDefinition perk = n.Perk;
        TowerDefinition tower = n.Tower;
        PerkState state = pm.GetState(tower, n.Index);

        accent.color = tower.color;
        icon.Show(perk.image, perk.displayName, tower.color);
        nameText.text = perk.displayName;
        branchText.text = tower.displayName;
        branchText.color = tower.color;

        string body = perk.description;
        if (perk.unlocksTier > 0)
            body += $"\n\n<color=#{UITheme.Hex(t.skillPoints)}>" +
                    string.Format(s.unlocksTierFormat, tower.displayName, tower.GetTier(perk.unlocksTier).name) + "</color>";
        bodyText.text = body.Trim();

        bool taken = state != PerkState.Owned && pm.WasTaken(perk);
        (string text, Color color) status = state switch
        {
            PerkState.Owned => atRisk ? (s.perkAtRiskLabel, t.danger) : (s.perkOwnedLabel, t.success),
            PerkState.Locked => (s.branchLockedLabel, t.danger),
            PerkState.NeedsPrevious => (Requires(tower, n.Index), t.warning),
            _ when taken => (s.perkTakenLabel, t.danger),
            _ => ("", t.textMuted),
        };
        statusText.text = status.text;
        statusText.color = status.color;

        bool available = state == PerkState.Available;
        bool showCost = state != PerkState.Owned && state != PerkState.Locked && state != PerkState.Revoked;
        costText.gameObject.SetActive(showCost);
        costText.text = $"{perk.cost} {s.skillPointsName}";
        costText.color = state == PerkState.CantAfford ? t.danger : t.skillPoints;

        buyButton.gameObject.SetActive(showCost);
        buyButton.interactable = available;
        buyBackground.color = available ? t.skillPoints : t.panelRaised;
        buyLabel.color = available ? t.textOnGold : t.textMuted;
        buyLabel.text = state == PerkState.CantAfford
            ? string.Format(s.errNeedSkillPoints, perk.cost - GameController.Instance.SkillPoints)
            : taken ? s.buyBackButton : s.buyButton;
    }

    private static string Requires(TowerDefinition tower, int index) =>
        index > 0 && tower.perks[index - 1] != null
            ? string.Format(GameStrings.Current.requiresFormat, tower.perks[index - 1].displayName)
            : "";
}
