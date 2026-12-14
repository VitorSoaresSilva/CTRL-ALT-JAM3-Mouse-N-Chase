using UnityEngine;

public enum DifficultyMode
{
    Easy = 0,
    Hard = 1,
    Chaos = 2
}

/// <summary>
/// Saved difficulty selection. Original serialized values stay unchanged;
/// match systems read these scales when a run starts.
/// </summary>
public static class GameDifficulty
{
    const string PrefKey = "GameDifficulty";

    public static DifficultyMode Current { get; private set; } = DifficultyMode.Easy;
    public static bool Loaded { get; private set; }

    public static bool IsHardOrChaos => Current == DifficultyMode.Hard || Current == DifficultyMode.Chaos;

    public static float TrafficAmountScale =>
        Current == DifficultyMode.Chaos ? 1.45f :
        Current == DifficultyMode.Hard ? 1f : 0.70f;

    public static float TrafficSpeedScale =>
        Current == DifficultyMode.Chaos ? 1.28f :
        Current == DifficultyMode.Hard ? 1.15f : 0.85f;

    public static float EnemySpeedScale =>
        Current == DifficultyMode.Chaos ? 1.28f :
        Current == DifficultyMode.Hard ? 1.18f : 0.85f;

    public static float MissionTimeScale =>
        Current == DifficultyMode.Chaos ? 0.72f :
        Current == DifficultyMode.Hard ? 0.82f : 1.25f;

    public static int FastResponseHitBonus =>
        Current == DifficultyMode.Chaos ? -2 :
        Current == DifficultyMode.Hard ? -1 : 1;

    public static float BossHitsScale =>
        Current == DifficultyMode.Chaos ? 1.4f :
        Current == DifficultyMode.Hard ? 1.25f : 0.80f;

    public static float MinimumVehicleSpacing =>
        Current == DifficultyMode.Chaos ? 9f :
        Current == DifficultyMode.Hard ? 14f : 24f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Bootstrap()
    {
        Load();
    }

    public static void Load()
    {
        int stored = PlayerPrefs.GetInt(PrefKey, (int)DifficultyMode.Easy);
        Current = Parse(stored);
        Loaded = true;
    }

    public static void Set(DifficultyMode mode)
    {
        Current = Parse((int)mode);
        PlayerPrefs.SetInt(PrefKey, (int)Current);
        PlayerPrefs.Save();
        Loaded = true;
    }

    static DifficultyMode Parse(int stored)
    {
        if (stored == (int)DifficultyMode.Hard)
            return DifficultyMode.Hard;
        if (stored == (int)DifficultyMode.Chaos)
            return DifficultyMode.Chaos;
        return DifficultyMode.Easy;
    }

    public static int ScaleCount(int amount)
    {
        if (!Loaded)
            Load();
        return Mathf.Max(4, Mathf.RoundToInt(amount * TrafficAmountScale));
    }

    public static float ScaleMissionTime(float seconds)
    {
        if (!Loaded)
            Load();
        return Mathf.Max(30f, seconds * MissionTimeScale);
    }
}
