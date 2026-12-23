using HarmonyLib;
using System;
using System.Linq;
using SettingsMenu.Components;
using SettingsMenu.Models;
using UnityEngine;
using UltrakULL.json;

namespace UltrakULL.Harmony_Patches;


[HarmonyPatch(typeof(SettingsPageBuilder))]
public static class SettingsPageBuilderPatch
{
    [HarmonyPatch(nameof(SettingsPageBuilder.BuildPage))] [HarmonyPrefix]
    public static void BuildPagePrefix(SettingsPageBuilder __instance, ref SettingsPage settingsPage)
    {
        if (__instance.name.ToUpper() != "GENERAL")
            return;

        settingsPage.categories = !settingsPage.categories.Contains(LanguageOptions.languageSettingsCategory)
            ? new [] {LanguageOptions.languageSettingsCategory}
                .Concat(settingsPage.categories)
                .ToArray()
            : settingsPage.categories;

        // SettingsPageBuilder is not ScriptableObject like settingsPage
        //   so we need to write the button event to it each time of build page fuck
        __instance.buttonEvents.Add(LanguageOptions.openLanguageFolderSettingsButtonEvent);

    }

    [HarmonyPatch(nameof(SettingsPageBuilder.BuildPage))] [HarmonyPostfix] [HarmonyPriority(1114)]
    public static void BuildPagePostfixForBindDropdown(SettingsPageBuilder __instance)
    {
        if (__instance.name.ToUpper() != "GENERAL"
            || !__instance.TryGetItemBuilderInstance<SettingsDropdown>(LanguageOptions.languageItem, out var dropdown))
            return;

        var languagesDisplayName = LanguageManager.GetAllLanguagesDisplayName();
        var languagesId = LanguageManager.GetAllLanguagesId();

        int currentIndex = Math.Max(0, Array.FindIndex(
            languagesId,
            id => LanguageManager.allLanguages.TryGetValue(id, out var lang)
                  && lang == LanguageManager.CurrentTextLanguage));

        dropdown.SetDropdownValue(currentIndex, notify: false);
        dropdown.onValueChanged.AddListener(index =>
        {
            if (index >= 0 && index < languagesDisplayName.Length)
                LanguageManager.TrySwitchLanguage(languagesId[index]);
        });
    }



    [HarmonyPatch(nameof(SettingsPageBuilder.BuildPage)), HarmonyPostfix]
    public static void BuildPagePostfix(SettingsPageBuilder __instance)
    {
        if (LanguageManager.IsEnglish)
            return;

        try
        {
            Logging.Debug($"Patching Page: {__instance.name}");
            var pageObj = __instance.gameObject;

            Action<GameObject> action = __instance.name.ToUpper() switch
            {
                "GENERAL" => Options.PatchGeneralOptions,
                "CONTROLS" => Options.PatchControlOptions,
                "GRAPHICS" => Options.PatchGraphicsOptions,
                "AUDIO" => Options.PatchAudioOptions,
                "ASSIST" => Options.PatchAssistOptions,
                "HUD" => Options.PatchHUDOptions,
                _ => null,
            };

            action?.Invoke(pageObj);

        }
        catch (Exception e)
        {
            Logging.Error("Something went wrong while patching options.");
            Logging.Error(e.ToString());
        }

    }
}
