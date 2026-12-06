using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Opens and closes the skill tree window
public class SkillTreeMenu : MonoBehaviour
{
    public static SkillTreeMenu Instance { get; private set; }
    public event Action<bool> OpenChanged;

    public RectTransform window;
    public CanvasGroup windowGroup;
    public CanvasGroup backdrop;
    public Button backdropButton;
    public Button closeButton;
    public TextMeshProUGUI titleText;
    [Tooltip("Optional: skill points in the window header.")]
    public TextMeshProUGUI skillPointsText;
    public float tweenTime = 0.15f;
    public KeyCode toggleKey = KeyCode.T;

    public bool IsOpen { get; private set; }

    private GameController gc;

    private void Awake()
    {
        Instance = this;
        SetGroup(windowGroup, false);
        SetGroup(backdrop, false);
    }

    private void Start()
    {
        gc = GameController.Instance;
        gc.GameEnded += OnGameEnded;
        gc.SkillPointsChanged += OnSkillPoints;

        closeButton.onClick.AddListener(Close);
        backdropButton.onClick.AddListener(Close);
        if (titleText != null) titleText.text = GameStrings.Current.skillTreeTitle.ToUpperInvariant();
        OnSkillPoints(gc.SkillPoints);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (gc == null) return;
        gc.GameEnded -= OnGameEnded;
        gc.SkillPointsChanged -= OnSkillPoints;
    }

    private void OnGameEnded(bool won) => Close();

    private void OnSkillPoints(int value)
    {
        if (skillPointsText != null) skillPointsText.text = value.ToString();
    }

    private void Update()
    {
        if (gc == null || !gc.HasGameStarted || gc.IsGameOver) return;
        if (Input.GetKeyDown(toggleKey)) Toggle();
        else if (IsOpen && Input.GetKeyDown(KeyCode.Escape)) Close();
    }

    public void Toggle() { if (IsOpen) Close(); else Open(); }
    public void Open() => SetOpen(true);
    public void Close() => SetOpen(false);

    private void SetOpen(bool open)
    {
        if (open == IsOpen) return;
        if (open && (gc == null || !gc.HasGameStarted || gc.IsGameOver)) return;
        IsOpen = open;

        Fade(windowGroup, open);
        Fade(backdrop, open);
        window.DOKill();
        if (open) window.localScale = Vector3.one * 0.96f;
        window.DOScale(open ? 1f : 0.96f, tweenTime).SetUpdate(true);
        OpenChanged?.Invoke(open);
    }

    private static void SetGroup(CanvasGroup g, bool on)
    {
        g.alpha = on ? 1f : 0f;
        g.interactable = on;
        g.blocksRaycasts = on;
    }

    private void Fade(CanvasGroup g, bool on)
    {
        g.DOKill();
        g.interactable = on;
        g.blocksRaycasts = on;
        g.DOFade(on ? 1f : 0f, tweenTime).SetUpdate(true);
    }
}
