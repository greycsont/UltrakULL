using HarmonyLib;
using UnityEngine.UI;
using UltrakULL.json;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using System.Reflection;
using System.Reflection.Emit;


using static UltrakULL.SceneObjects;

namespace UltrakULL.Harmony_Patches;

// Main menu
[HarmonyPatch(typeof(LevelSelectLeaderboard))]
public static class LocalizeLevelSelectLeaderboard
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
}

[HarmonyPatch(typeof(LevelSelectLeaderboard))]
public static class LevelSelectLeaderboardFetchPatch
{
    private static MethodBase TargetMethod()
    {
        var stateMachine = typeof(LevelSelectLeaderboard)
            .GetNestedTypes(BindingFlags.NonPublic)
            .FirstOrDefault(t => t.Name.StartsWith("<Fetch>d__"));

        return AccessTools.Method(stateMachine, "MoveNext");
    }

    [HarmonyTranspiler]
    public static IEnumerable<CodeInstruction> FetchTranspiler(IEnumerable<CodeInstruction> instructions)
    {
        var codeMatcher = new CodeMatcher(instructions);

        return codeMatcher
            .MatchForward(false,
                new CodeMatch(i => i.Calls(LeaderboardHelper.ToUpperMethodInfo)))
            .ThrowIfInvalid("Didn't find the ToUpper() in the LevelSelectLeaderboard.Fetch()")
            .Insert(new CodeInstruction(OpCodes.Call, LeaderboardHelper.LocalizeDifficultyMehodInfo))
            .InstructionEnumeration();
    }
}
