using HarmonyLib;
using AngryLevelLoader.Fields;
using TMPro;
using UltrakULL.json;
using UnityEngine.UI;

namespace UltrakULL;

[PatchTrigger("AngryLevelLoader.Managers.ConfigManager", "InitializeConfig")]
[HarmonyPatch(typeof(OnlineLevelField))]
public static class OnlineLevelFieldPatch
{
    [HarmonyPatch(nameof(OnlineLevelField.OnCreateUI))] [HarmonyPostfix]
    public static void LocalizeOnlineLevelListPanel(OnlineLevelField __instance)
    {
        if (LanguageManager.IsEnglish) return;
        if (!LanguageManager.IsAngryTranslationLoaded) return;
        if (!__instance.inited) return;

        var onlineLevel = LanguageManager.CurrentTextLanguage.angry.angryUi.onlineLevel;

        __instance.currentUi.changelog.GetComponentInChildren<Text>(true).Localize(onlineLevel.changelog);
        __instance.currentUi.update.GetComponentInChildren<Text>(true).Localize(onlineLevel.update);
        __instance.currentUi.install.GetComponentInChildren<Text>(true).Localize(onlineLevel.install);
    }

    [HarmonyPatch(nameof(OnlineLevelField.SearchKeywords), methodType: MethodType.Setter)] [HarmonyPostfix]
    public static void LocalizeOnlineLevelFieldTitle(OnlineLevelField __instance)
    {
        if (LanguageManager.IsEnglish) return;
        if (!LanguageManager.IsAngryTranslationLoaded) return;
        if (__instance.currentUi == null) return;

        var onlineLevel = LanguageManager.CurrentTextLanguage.angry.angryUi.onlineLevel;
        var status = LanguageManager.CurrentTextLanguage.angry.angryUi.bundleStatus;

        var t = __instance.currentUi.infoText.text;
        t = t.Replace("<color=red>(OUTDATED/LOCKED)</color>", $"<color=red>{onlineLevel.outdateAndLocked}</color>");
        t = t.Replace("Author: ", $"{onlineLevel.author}");
        t = t.Replace("Size: ", $"{onlineLevel.size}");

        __instance.currentUi.infoText.text = t;
    }

    [HarmonyPatch(nameof(OnlineLevelField.GetStatusString))] [HarmonyPostfix]
    public static void LocalizeStatusString(ref string __result)
    {
        if (LanguageManager.IsEnglish) return;
        if (!LanguageManager.IsAngryTranslationLoaded) return;

        var status = LanguageManager.CurrentTextLanguage.angry.angryUi.bundleStatus;

        __result = __result switch
        {
            "<color=red><b>Network error</b></color>"     => $"<color=red><b>{status.networkError}</b></color>",
            "<color=red><b>Validation error</b></color>"  => $"<color=red><b>{status.validationError}</b></color>",
            "<color=red><b>File was modified</b></color>" => $"$<color=red><b>{status.fileWasModified}</b></color>",
            "<color=red><b>Invalid Link</b></color>"      => $"<color=red><b>{status.invalidLink}</b></color>",
            "<color=red><b>Locked</b></color>"            => $"<color=red><b>{status.locked}</b></color>",
            "<color=red>Not installed</color>"            => $"<color=red>{status.notInstalled}</color>",
            "<color=#00FFFF>Update available</color>"     => $"<color=#00FFFF>{status.updateAvailable}</color>",
            "<color=#00FF00>Installed</color>"            => $"<color=#00FF00>{status.installed}</color>",
            _ => __result,
        };
    }
}
