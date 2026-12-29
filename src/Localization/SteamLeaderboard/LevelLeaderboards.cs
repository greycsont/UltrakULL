using HarmonyLib;
using UnityEngine.UI;
using UltrakULL.json;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;


using static UltrakULL.SceneObjects;

namespace UltrakULL.Harmony_Patches;

// Main menu
[HarmonyPatch(typeof(LevelSelectLeaderboard))]
public class LocalizeLevelSelectLeaderboard
{
    [HarmonyPatch(nameof(LevelSelectLeaderboard.OnEnable))] [HarmonyPostfix]
    public static void LevelLeaderboardPatch_Postfix(LevelSelectLeaderboard __instance)
    {
        if(LanguageManager.IsEnglish)
            return;

        __instance.anyPercentLabel.Localize(LanguageManager.CurrentLanguage.frontend.leaderboard_anyPercent);
        __instance.pRankLabel.Localize(LanguageManager.CurrentLanguage.frontend.leaderboard_pPercent);

        __instance.noItemsPanel.Localize<Text>(LanguageManager.CurrentLanguage.frontend.leaderboard_noEntries,
            path: ["Text"]);
    }

    [HarmonyPatch(nameof(LevelSelectLeaderboard.Fetch))] [HarmonyTranspiler]
    public static IEnumerable<CodeInstruction> FetchTranspiler(IEnumerable<CodeInstruction> instructions)
    {
        var codeMatcher = new CodeMatcher(instructions);
        return codeMatcher.InstructionEnumeration();
    }
}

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
