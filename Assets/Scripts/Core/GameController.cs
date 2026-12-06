using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    public static GameController Instance { get; private set; }

    [Header("Rules")]
    [Tooltip("Skill points at the start. Models that reach HQ cost skill points; drop below 0 and you lose.")]
    public int startingSkillPoints = 5;
    [Tooltip("Waves to play. 0 = every wave defined in the spawner (capped at that number either way).")]
    public int totalWaves = 2;

    [Header("AI pressure")]
    [Tooltip("Pressure needed to fill the meter. Each model that reaches HQ adds its Pressure Per Hit.")]
    public float pressureLimit = 9f;
    [Tooltip("What the AI does as the meter fills. After the last stage (or a branch lock) the meter empties.")]
    public PressureStage[] pressureStages =
    {
        new PressureStage { at = 1f / 3f, perksLost = 1 },
        new PressureStage { at = 2f / 3f, perksLost = 2 },
        new PressureStage { at = 3f / 3f, perksLost = 3, locksBranch = true },
    };

    [Header("Game speed")]
    [Tooltip("Speeds the speed button cycles through.")]
    public float[] speedSteps = { 1f, 2f };

    [Header("References")]
    public EnemySpawner spawner;

    // Events
    public event Action<int> SkillPointsChanged;
    public event Action<int> PurchaseFailed;
    public event Action<EnemyDefinition, int> BaseHit;
    public event Action<float> PressureAdded;
    public event Action<PressureStage> PressureStageReached;
    public event Action PressureReset;
    public event Action<int> SetupStarted;
    public event Action<int> WaveStarted;
    public event Action<bool> GameEnded;
    public event Action<string, MessageType> MessageRequested;
    public event Action<float> SpeedChanged;
    public event Action<bool> PausedChanged;

    public FactionDefinition[] Factions { get; private set; }
    public GameStats Stats { get; } = new GameStats();

    private readonly Dictionary<FactionDefinition, int> totalHits = new();

    private int skillPoints;
    public int SkillPoints
    {
        get => skillPoints;
        private set { skillPoints = value; SkillPointsChanged?.Invoke(skillPoints); }
    }

    // AI pressure
    private const float StageEpsilon = 0.0001f;
    public float Pressure { get; private set; }
    public float Pressure01 => pressureLimit > 0f ? Mathf.Clamp01(Pressure / pressureLimit) : 0f;
    public int StageIndex { get; private set; }
    public PressureStage NextStage =>
        pressureStages != null && StageIndex < pressureStages.Length ? pressureStages[StageIndex] : null;

    public bool IsGameOver { get; private set; }
    public bool HasGameStarted { get; private set; }
    public bool HasWaveStarted { get; private set; }
    public int currentWave { get; private set; }
    public int SpeedIndex { get; private set; }
    public float SpeedMultiplier =>
        speedSteps != null && speedSteps.Length > 0 ? speedSteps[Mathf.Clamp(SpeedIndex, 0, speedSteps.Length - 1)] : 1f;
    public bool IsPaused { get; private set; }

    public int TotalWaves
    {
        get
        {
            if (spawner == null) return Mathf.Max(1, totalWaves);
            return totalWaves > 0 ? Mathf.Min(totalWaves, spawner.WaveCount) : spawner.WaveCount;
        }
    }
    public bool IsFinalWave => currentWave >= TotalWaves - 1;

    private void Awake()
    {
        Instance = this;
        if (spawner == null) spawner = FindFirstObjectByType<EnemySpawner>();
        Factions = spawner.enemyTypes.Where(t => t != null && t.faction != null).Select(t => t.faction).Distinct().ToArray();

        skillPoints = startingSkillPoints;
        currentWave = 0;
        ApplyTimeScale();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Update()
    {
        if (IsGameOver || !HasGameStarted) return;
        if (HasWaveStarted) CheckWaveEnd();
    }

    public int GetTotalHits(FactionDefinition f) => f != null && totalHits.TryGetValue(f, out int v) ? v : 0;

    // AI pressure
    public void AddPressure(float amount)
    {
        if (amount <= 0f || IsGameOver || pressureLimit <= 0f) return;
        Pressure = Mathf.Min(Pressure + amount, pressureLimit);
        PressureAdded?.Invoke(amount);

        // One hit can cross more than one stage
        while (NextStage != null && Pressure01 + StageEpsilon >= NextStage.at)
        {
            PressureStage stage = NextStage;
            StageIndex++;
            PressureStageReached?.Invoke(stage);

            if (stage.locksBranch || NextStage == null)
            {
                ResetPressure();
                return;
            }
        }
    }

    private void ResetPressure()
    {
        Pressure = 0f;
        StageIndex = 0;
        PressureReset?.Invoke();
    }

    // Economy
    public void EnemyKilled(EnemyController enemy)
    {
        if (IsGameOver || enemy == null || enemy.Definition == null) return;
        int reward = enemy.Definition.reward;
        Stats.enemiesKilled++;
        Stats.skillPointsEarned += reward;
        SkillPoints += reward;
    }

    public bool CanAfford(int cost) => SkillPoints >= cost;

    public bool Purchase(int cost)
    {
        if (IsGameOver) return false;
        if (!CanAfford(cost))
        {
            PurchaseFailed?.Invoke(cost);
            return false;
        }
        Stats.skillPointsSpent += cost;
        SkillPoints -= cost;
        return true;
    }

    public void Refund(int amount)
    {
        if (amount > 0) SkillPoints += amount;
    }

    // HQ
    public void EnemyReachedBase(EnemyController enemy)
    {
        if (IsGameOver || enemy == null || enemy.Definition == null) return;
        EnemyDefinition definition = enemy.Definition;
        int lost = Mathf.Max(0, enemy.SkillPointsLostOnHit);

        Stats.breaches++;
        Stats.skillPointsLostToBreaches += lost;
        FactionDefinition f = definition.faction;
        if (f != null) totalHits[f] = GetTotalHits(f) + 1;

        SkillPoints -= lost;
        BaseHit?.Invoke(definition, lost);

        if (SkillPoints < 0)
        {
            EndGame(false);
            return;
        }

        AddPressure(definition.pressurePerHit);
    }

    // General damage to the base (i.e. explosions, aoe)
    public void DamageToBase(EnemyDefinition definition, int damageVal)
    {
        if (IsGameOver) return;
        BaseHealth = Mathf.Max(BaseHealth - damageVal, 0);
        BaseHealthChanged?.Invoke(BaseHealth, MaxBaseHealth);
        BaseHit?.Invoke(definition, definition.damageToBase);

        FactionDefinition f = definition.faction;
        if (f != null) totalHits[f] = GetTotalHits(f) + 1;
        AddPressure(definition.pressurePerHit);

        if (BaseHealth <= 0) EndGame(false);
    }

    // Messages
    public void ShowMessage(string message, MessageType type = MessageType.Info) =>
        MessageRequested?.Invoke(message, type);

    // Waves
    public void StartGame()
    {
        if (HasGameStarted) return;
        HasGameStarted = true;
        SetupStarted?.Invoke(currentWave);
    }

    public void StartWave()
    {
        if (HasWaveStarted) return;
        HasWaveStarted = true;
        WaveStarted?.Invoke(currentWave);
    }

    private void CheckWaveEnd()
    {
        if (spawner == null || !spawner.FinishedSpawning) return;
        if (EnemyController.Alive.Count > 0) return;

        int cleared = currentWave;
        Stats.wavesCleared++;
        currentWave++;

        if (currentWave >= TotalWaves)
        {
            EndGame(true);
        }
        else
        {
            ShowMessage(string.Format(GameStrings.Current.waveClearedFormat, cleared + 1), MessageType.Success);
            SetupWave();
        }
    }

    private void SetupWave()
    {
        HasWaveStarted = false;
        spawner.ResetSpawner();
        SetupStarted?.Invoke(currentWave);
    }

    private void EndGame(bool won)
    {
        if (IsGameOver) return;
        IsGameOver = true;
        Time.timeScale = 0f;
        GameEnded?.Invoke(won);
    }

    // Game speed
    public void CycleSpeed()
    {
        if (speedSteps == null || speedSteps.Length == 0) return;
        SetSpeedIndex((SpeedIndex + 1) % speedSteps.Length);
    }

    public void SetSpeedIndex(int index)
    {
        if (speedSteps == null || speedSteps.Length == 0) return;
        index = Mathf.Clamp(index, 0, speedSteps.Length - 1);
        if (index == SpeedIndex) return;
        SpeedIndex = index;
        ApplyTimeScale();
        SpeedChanged?.Invoke(SpeedMultiplier);
    }

    public void SetPaused(bool paused)
    {
        if (paused == IsPaused) return;
        IsPaused = paused;
        ApplyTimeScale();
        PausedChanged?.Invoke(paused);
    }

    private void ApplyTimeScale()
    {
        if (IsGameOver) { Time.timeScale = 0f; return; }
        Time.timeScale = IsPaused ? 0f : SpeedMultiplier;
    }

    // Scenes
    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu", LoadSceneMode.Single);
    }

    public void LoadScene(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName)) return;
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
    }


    // Encoding for enemies who split on death. Required in GameController as the enemy being destroyed interrupts the routine.

    public void SpawnSplitChildren(EnemyController parent, EnemyDefinition childDef, int childAmount, float childDelay)
    {
        // Store parent information which will be deleted as enemy is dead
        Vector3 parentPosition = parent.transform.position;
        Vector3 parentDestination = parent.agent.destination;
        StartCoroutine(SpawnChildren(parent, parentPosition, parentDestination, childDef, childAmount, childDelay));
    }

    private IEnumerator SpawnChildren(EnemyController parent, Vector3 parentPosition, Vector3 parentDestination, EnemyDefinition childDef, int childAmount, float childDelay)
    {
        // This is not a clean implementation.
        // Need to immediately spawn and store first child, then use this EnemyController to spawn the next one.
        EnemyController child = Instantiate(parent, parentPosition, Quaternion.identity);
        child.Init(childDef);
        child.SetTargetDestination(parentDestination);
        yield return new WaitForSeconds(childDelay);

        for (int i = 1; i < childAmount; i++)
        {
            EnemyController childClone = Instantiate(child, parentPosition, Quaternion.identity);
            childClone.Init(childDef);
            childClone.SetTargetDestination(parentDestination);
            yield return new WaitForSeconds(childDelay);
        }
    }
}