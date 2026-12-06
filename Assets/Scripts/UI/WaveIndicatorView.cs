using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WaveIndicatorView : MonoBehaviour
{
    public RectTransform pill;
    [Tooltip("Optional: tinted pink on the final wave.")]
    public Image pillBackground;
    public TextMeshProUGUI waveText;
    public Image progressFill;
    public WaveBanner banner;

    private GameController gc;
    private Color normalBackground;

    private void Start()
    {
        gc = GameController.Instance;
        if (pillBackground != null) normalBackground = pillBackground.color;
        gc.WaveStarted += OnWaveStarted;
        gc.SetupStarted += OnSetupStarted;
        Refresh();
    }

    private void OnDestroy()
    {
        if (gc == null) return;
        gc.WaveStarted -= OnWaveStarted;
        gc.SetupStarted -= OnSetupStarted;
    }

    private void Update()
    {
        EnemySpawner sp = gc.spawner;
        int total = sp.TotalThisWave;
        if (gc.HasWaveStarted)
        {
            int defeated = Mathf.Max(0, sp.SpawnedThisWave - EnemyController.Alive.Count);
            progressFill.fillAmount = total > 0 ? (float)defeated / total : 0f;
        }
        else
        {
            progressFill.fillAmount = 0f;
        }
    }

    private void OnSetupStarted(int wave) => Refresh();

    private void OnWaveStarted(int wave)
    {
        Refresh();
        GameStrings s = GameStrings.Current;
        if (banner != null) banner.Play(gc.IsFinalWave ? s.finalWave : string.Format(s.waveBannerFormat, wave + 1), pill);
    }

    private void Refresh()
    {
        GameStrings s = GameStrings.Current;
        UITheme t = UITheme.Current;
        bool final = gc.IsFinalWave && gc.TotalWaves > 1;
        int n = Mathf.Min(gc.currentWave + 1, gc.TotalWaves);

        waveText.text = final ? s.finalWave : string.Format(s.waveFormat, n, gc.TotalWaves);
        waveText.color = final ? t.danger : t.textPrimary;
        if (pillBackground != null)
            pillBackground.color = final ? Color.Lerp(normalBackground, t.danger, 0.55f) : normalBackground;
    }
}
