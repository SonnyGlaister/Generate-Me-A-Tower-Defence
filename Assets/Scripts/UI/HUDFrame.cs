using DG.Tweening;
using UnityEngine;

// Fades and pulses when skill points are low
public class HUDFrame : MonoBehaviour
{
    public static HUDFrame Instance { get; private set; }

    public CanvasGroup alarmGroup;
    public float fadeTime = 0.25f;
    public float pulseTime = 0.45f;
    [Range(0f, 1f)] public float minPulseAlpha = 0.65f;

    private bool alarmOn;

    private void Awake()
    {
        Instance = this;
        if (alarmGroup != null) alarmGroup.alpha = 0f;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (alarmGroup != null) alarmGroup.DOKill();
    }

    public void SetAlarm(bool on)
    {
        if (on == alarmOn || alarmGroup == null) return;
        alarmOn = on;
        alarmGroup.DOKill();

        if (on)
        {
            alarmGroup.DOFade(1f, fadeTime).SetUpdate(true).OnComplete(() =>
                alarmGroup.DOFade(minPulseAlpha, pulseTime).SetLoops(-1, LoopType.Yoyo).SetUpdate(true));
        }
        else
        {
            alarmGroup.DOFade(0f, fadeTime).SetUpdate(true);
        }
    }
}
