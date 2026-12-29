using System;
using System.Collections.Generic;
using TMPro;
using UltrakULL.Harmony_Patches;
using UltrakULL.json;
using UnityEngine;
using UnityEngine.InputSystem.HID;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

using static UltrakULL.SceneObjects;

namespace UltrakULL;

public static partial class Options
{

    static public void PatchGeneralOptions(GameObject generalOptions)
    {
        //General options
        GameObject generalContent = FindDescendant(generalOptions, "Scroll Rect", "Contents");
        // -- LANGUAGE --
        generalContent.Localize<TextMeshProUGUI>("-- {0} --".FormatWith(LanguageManager.CurrentLanguage.options.language_title),
            path: ["-- Language --", "Text"]);

        generalContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.language_displayLanguage,
            path: ["Display Language", "Text"]);

        generalContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.language_voiceLanguage,
            path: ["Voice Language", "Text"]);

        generalContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.language_languageFolder,
            path: ["Language Folder", "Text"]);

        generalContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.language_open,
            path: ["Language Folder", "Action Button(Clone)", "Text"]);

        //-- WEAPONS --
        generalContent.Localize<TextMeshProUGUI>("-- {0} --".FormatWith(LanguageManager.CurrentLanguage.options.controls_weapons), 
            path: ["-- Weapons --", "Text"]);

        generalContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.general_rememberWeapon, 
            path: ["Remember Last Used Weapon Variation", "Text"]);

        generalContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.general_weaponPosition, 
            path: ["Weapon Position", "Text"]);


        //Have to patch directly from the Dropdown.OptionData list.
        generalContent.Localize<TMP_Dropdown>(dropdown =>
        {
            var weaponPosListText = dropdown.options;

            weaponPosListText[0].Localize(LanguageManager.CurrentLanguage.options.general_weaponPositionRight);
            weaponPosListText[1].Localize(LanguageManager.CurrentLanguage.options.general_weaponPositionMiddle);
            weaponPosListText[2].Localize(LanguageManager.CurrentLanguage.options.general_weaponPositionLeft);
        }, path: ["Weapon Position", "Dropdown(Clone)"]);

        //-- SCREEN -- goes here
        generalContent.Localize<TextMeshProUGUI>("-- {0} --".FormatWith(LanguageManager.CurrentLanguage.options.general_screen),
            path: ["-- Screen --", "Text"]);

        generalContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.general_screenShake,
            path: ["Screenshake", "Text"]);

        generalContent.Localize<SliderValueToText>(slider =>
        {
            slider.ifMin = LanguageManager.CurrentLanguage.options.general_screenShakeMinimum.Or(slider.ifMin);
            slider.ifMax = LanguageManager.CurrentLanguage.options.general_screenShakeMaximum.Or(slider.ifMax);
        }, path: ["Screenshake", "Slider Button(Clone)", "Slider", "Text"]);

        generalContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.general_parryFlash,
            path: ["Parry Screen Flash", "Text"]);

        generalContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.general_cameraTilt,
            path: ["Camera Tilt", "Text"]);

        //-- MISC --
        generalContent.Localize<TextMeshProUGUI>("-- {0} --".FormatWith(LanguageManager.CurrentLanguage.options.general_misc),
            path: ["-- Misc --", "Text"]);

        generalContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.general_seasonalEvent,
            path: ["Seasonal Events", "Text"]);

        generalContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.general_levelLeaderboards,
            path: ["Level Leaderboards", "Text"]);

        generalContent.Localize<Transform>(content =>
        {
            // I love and hate Unity
            //   https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/transform
            //   check the Remarks section
            foreach (Transform child in content)
            {
                if (child.name != "Mission Restart/Quit Warning")
                    continue;

                child.gameObject.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.general_restartWarning, 
                    path: ["Text"]);

                var restartWarningList = FindDescendant(child.gameObject, "Dropdown(Clone)");
                var restartWarningDropdown = restartWarningList.GetComponent<TMP_Dropdown>();
                var restartWarningListText = restartWarningDropdown.options;
                restartWarningListText[0].Localize(LanguageManager.CurrentLanguage.options.general_restartWarningAlwaysOn);
                restartWarningListText[1].Localize(LanguageManager.CurrentLanguage.options.general_restartWarningOnlyCG);
                restartWarningListText[2].Localize(LanguageManager.CurrentLanguage.options.general_restartWarningAlwaysOff);
                break;
            }
        }, path: []);

        generalContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.general_sandboxOverwrite,
            path: ["Sandbox Save Overwrite Warning", "Text"]);

        generalContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.general_discordRpc,
            path: ["Discord Integration", "Text"]);

        generalContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.general_advancedOptions,
            path: ["Advanced Options", "Text"]);

        generalContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.general_advancedOptionsCustomize,
            path: ["Advanced Options", "Action Button(Clone)", "Text"]);
    }
}
