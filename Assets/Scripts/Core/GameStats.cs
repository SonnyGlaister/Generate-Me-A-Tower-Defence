// Per-game numbers shown on the end screen
[System.Serializable]
public class GameStats
{
    public int enemiesKilled;
    public int skillPointsEarned;
    public int skillPointsSpent;
    public int wavesCleared;

    public int breaches;
    public int skillPointsLostToBreaches;
    public int perksLost;
    public int branchesLocked;
}