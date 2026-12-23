using HarmonyLib;
using AngryLevelLoader.Fields;
using UltrakULL.json;

namespace UltrakULL;

[HarmonyPatch(typeof(ConfigPanelForBundles))]
public static class ConfigPanelForBundlesPatch
{
    [HarmonyPatch(nameof(ConfigPanelForBundles.CreateUI))] [HarmonyPostfix]
    public static void LocalizeOpenButton(ConfigPanelForBundles __instance)
    {
        if (LanguageManager.IsEnglish) return;
        if (!LanguageManager.IsAngryTranslationLoaded) return;

        var open = LanguageManager.CurrentTextLanguage?.angry?.angryUi.rootPanel?.open;

        __instance.buttonText = open;
    }
}
