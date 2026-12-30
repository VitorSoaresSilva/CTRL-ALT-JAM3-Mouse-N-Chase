using UnityEngine;

/// <summary>
/// Picks voice clips for the current game language, with a fallback if one side is missing.
/// </summary>
public static class LocalizedVoiceClips
{
    public static bool IsEnglish =>
        LocalizationService.CurrentLanguage == LocalizationCatalog.English;

    public static AudioClip Pick(AudioClip portuguese, AudioClip english)
    {
        if (IsEnglish)
            return english != null ? english : portuguese;
        return portuguese != null ? portuguese : english;
    }

    public static AudioClip[] PickArray(AudioClip[] portuguese, AudioClip[] english)
    {
        AudioClip[] preferred = IsEnglish ? english : portuguese;
        if (HasClip(preferred))
            return preferred;
        return IsEnglish ? portuguese : english;
    }

    static bool HasClip(AudioClip[] clips)
    {
        if (clips == null)
            return false;

        for (int i = 0; i < clips.Length; i++)
        {
            if (clips[i] != null)
                return true;
        }

        return false;
    }
}
