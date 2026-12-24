using HarmonyLib;
using TMPro;
using UltrakULL.json;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


using static UltrakULL.SceneObjects;

namespace UltrakULL.Harmony_Patches;

[HarmonyPatch(typeof(SceneHelper))]
public class SceneHelperPatch
{
    /// <summary>
    /// This patch will active after scene loaded
    /// not when loading blocker enabled
    /// </summary>
    /// <param name="__instance"></param>
    [HarmonyPatch(nameof(SceneHelper.OnSceneLoaded))] [HarmonyPrefix]
    public static void LoadingTextPatch_Postfix(SceneHelper __instance)
    {
        string loadingText;

        if(LanguageManager.IsEnglish)
        {
            loadingText = "LOADING";
        }
        else
        {
            loadingText = LanguageManager.CurrentTextLanguage.Json.misc.loading;
        }

        __instance.loadingBlocker.Localize<TextMeshProUGUI>(loadingText,
            path: ["Panel", "Text"]);
    }
}
