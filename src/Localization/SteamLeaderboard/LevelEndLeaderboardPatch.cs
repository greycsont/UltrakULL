using HarmonyLib;
using UltrakULL.json;
using TMPro;

namespace UltrakULL;

// End menu
[HarmonyPatch(typeof(LevelEndLeaderboard))]
public static class LocalizeLevelEndLeaderboard
{
        
    [HarmonyPatch(nameof(LevelEndLeaderboard.Update))] [HarmonyPostfix]
    public static void LevelLeaderboardEndPatch_Postfix(LevelEndLeaderboard __instance)
    {
        if(LanguageManager.IsEnglish)
            return;

        __instance.leaderboardType.Localize(
            __instance.displayPRank 
            ? LanguageManager.CurrentLanguage.frontend.leaderboard_pPercent
            : LanguageManager.CurrentLanguage.frontend.leaderboard_anyPercent);

        __instance.loadingPanel.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.cyberGrind.cybergrind_connectingToSteam,
            path: []);

        __instance.loadingPanel.transform.parent.gameObject.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.frontend.leaderboard_reminder,
            path: ["SettingsReminder"]);
    }
}
