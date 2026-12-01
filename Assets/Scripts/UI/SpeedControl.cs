using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Game speed button (1x/2x)
public class SpeedControl : MonoBehaviour
{
    public Button button;
    public TextMeshProUGUI label;
    [Tooltip("Optional: tinted while running faster than 1x.")]
    public Image background;
    public TooltipTrigger tooltip;
    public KeyCode hotkey = KeyCode.F;

    private GameController gc;
    private Color normalColor;

    private void Start()
    {
        gc = GameController.Instance;
        if (background != null) normalColor = background.color;

        button.onClick.AddListener(OnClicked);
        if (tooltip != null) tooltip.Provider = () =>
        {
            GameStrings s = GameStrings.Current;
            return (s.speedTooltipTitle, string.Format(s.speedTooltip, hotkey), (Color?)UITheme.Current.info);
        };

        gc.SpeedChanged += OnSpeedChanged;
        gc.GameEnded += OnGameEnded;
        Refresh();
    }

    private void OnDestroy()
    {
        if (gc == null) return;
        gc.SpeedChanged -= OnSpeedChanged;
        gc.GameEnded -= OnGameEnded;
    }

    private void Update()
    {
        if (gc.IsGameOver || gc.IsPaused) return;
        if (Input.GetKeyDown(hotkey)) gc.CycleSpeed();
    }

    private void OnClicked()
    {
        gc.CycleSpeed();
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
    }

    private void OnSpeedChanged(float speed)
    {
        Refresh();
        button.transform.DOKill(true);
        button.transform.DOPunchScale(Vector3.one * 0.12f, 0.2f, 1, 0f).SetUpdate(true);
    }

    private void OnGameEnded(bool won) => button.interactable = false;

    private void Refresh()
    {
        UITheme t = UITheme.Current;
        bool fast = gc.SpeedMultiplier > 1f;
        label.text = string.Format(GameStrings.Current.speedFormat, gc.SpeedMultiplier);
        label.color = fast ? t.warning : t.textPrimary;
        if (background != null) background.color = fast ? Color.Lerp(normalColor, t.warning, 0.35f) : normalColor;
    }
}