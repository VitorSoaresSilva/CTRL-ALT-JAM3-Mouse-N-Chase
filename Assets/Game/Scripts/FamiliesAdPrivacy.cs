using Unity.Services.LevelPlay;

/// <summary>
/// Child-directed LevelPlay flags. Must run before <see cref="LevelPlay.Init"/>.
/// Target audience is ages 6-15, so every user is treated as a child.
/// </summary>
public static class FamiliesAdPrivacy
{
    public static void ApplyChildDirectedTreatment()
    {
        LevelPlayPrivacySettings.SetCOPPA(true);
        LevelPlayPrivacySettings.SetGDPRConsent(false);
        LevelPlayPrivacySettings.SetCCPA(true);
        LevelPlay.SetMetaData("is_deviceid_optout", "true");
        LevelPlay.SetMetaData("is_child_directed", "true");
        LevelPlay.SetMetaData("UnityAds_coppa", "true");
        LevelPlay.SetMetaData("Google_Family_Self_Certified_SDKS", "true");
    }
}
