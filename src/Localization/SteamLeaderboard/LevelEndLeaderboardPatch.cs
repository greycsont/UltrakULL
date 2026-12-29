using HarmonyLib;
using UltrakULL.json;
using TMPro;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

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

[HarmonyPatch(typeof(LevelEndLeaderboard))]
public static class LevelEndLeaderboardFetchPatch
{
    private static MethodBase TargetMethod()
    {
        var stateMachine = typeof(LevelEndLeaderboard)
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
            .ThrowIfInvalid("Didn't find the ToUpper() in the LevelEndLeaderboard.Fetch()")
            .Insert(new CodeInstruction(OpCodes.Call, LeaderboardHelper.LocalizeDifficultyMehodInfo))
            .InstructionEnumeration();
    }
}
