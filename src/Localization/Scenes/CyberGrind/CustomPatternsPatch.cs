using HarmonyLib;
using System;
using UnityEngine;
using UnityEngine.UI;
using UltrakULL.json;

namespace UltrakULL.Harmony_Patches;


//@Override
//Overrides the Toggle function from the CustomPatterns class for the toggle text.
// It's used in the cybergrind terminal
[HarmonyPatch(typeof(CustomPatterns))]
public static class CustomPatternsPatch
{
    [HarmonyPatch(nameof(CustomPatterns.Awake))] [HarmonyPostfix]
    public static void AwakePostfix(CustomPatterns __instance)
    {
        if(LanguageManager.IsEnglish)
            return;

        __instance.stateButtonText.Localize(LanguageManager.CurrentLanguage.cyberGrind.cybergrind_patternsSwitchButton);
    }
    [HarmonyPatch(nameof(CustomPatterns.Toggle))] [HarmonyPostfix]
    public static void TogglePostfix(CustomPatterns __instance)
    {
        if(LanguageManager.IsEnglish)
            return;

        __instance.stateButtonText.Localize(MonoSingleton<EndlessGrid>.Instance.customPatternMode 
            ? LanguageManager.CurrentLanguage.cyberGrind.cybergrind_patternsSwitchButtonNot
                : LanguageManager.CurrentLanguage.cyberGrind.cybergrind_patternsSwitchButton);

    }
}
