using UnityEngine;

/// <summary>
/// Saved graphics quality. Baixo/Médio/Alto map to Performant, Balanced and High Fidelity.
/// Devices with 4 GB RAM or less start on Performant until the player picks a level.
/// </summary>
public static class GameGraphicsQuality
{
    public const int Low = 0;
    public const int Medium = 1;
    public const int High = 2;
    public const int LowMemoryMegabytes = 4096;

    const string PrefKey = "GraphicsQuality";
    const string ChosenKey = "GraphicsQualityChosen";

    public static int Current { get; private set; } = Medium;
    public static bool Loaded { get; private set; }
    public static bool Chosen { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Bootstrap()
    {
        Load();
        Apply();
    }

    public static bool IsLowMemoryDevice()
    {
        int ram = SystemInfo.systemMemorySize;
        return ram > 0 && ram <= LowMemoryMegabytes;
    }

    public static void Load()
    {
        Chosen = PlayerPrefs.GetInt(ChosenKey, 0) != 0;
        if (Chosen)
            Current = Clamp(PlayerPrefs.GetInt(PrefKey, DefaultLevel()));
        else
            Current = DefaultLevel();

        Loaded = true;
    }

    public static void Set(int level)
    {
        Current = Clamp(level);
        Chosen = true;
        PlayerPrefs.SetInt(PrefKey, Current);
        PlayerPrefs.SetInt(ChosenKey, 1);
        PlayerPrefs.Save();
        Loaded = true;
        Apply();
        MobileRuntimeHardening.NotifyUserQualityChanged();
    }

    public static void Apply()
    {
        if (!Loaded)
            Load();

        if (QualitySettings.GetQualityLevel() != Current)
            QualitySettings.SetQualityLevel(Current, true);
    }

    public static int DefaultLevel()
    {
        if (IsLowMemoryDevice())
            return Low;

        int platformDefault = QualitySettings.GetQualityLevel();
        return Clamp(platformDefault);
    }

    static int Clamp(int level)
    {
        if (level <= Low)
            return Low;
        if (level >= High)
            return High;
        return Medium;
    }
}
