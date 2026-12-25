using HarmonyLib;
using TMPro;

using static UltrakULL.SceneObjects;

using UltrakULL.json;

namespace UltrakULL;

[HarmonyPatch(typeof(DeathSequence))]
public static class DeathSequencePatch
{
    [HarmonyPatch(nameof(DeathSequence.OnEnable))] [HarmonyPostfix]
    public static void LocalizeBlackScreenAndSequence(DeathSequence __instance)
    {
        if (LanguageManager.IsEnglish)
            return;

        // The best way I could think of
        __instance.tabl.fullText = LanguageManager.CurrentLanguage.misc.DeathSequence.Or(__instance.tabl.fullText);

        // the prime sanctum's death sequence will not translate without this bs
        __instance.tabl.gameObject.Localize<TMP_Text>(LanguageManager.CurrentLanguage.misc.DeathSequence,
            path: []);

        var deathScreenText = LanguageManager.CurrentLanguage.misc.youDied1 + "\n\n\n\n\n" + LanguageManager.CurrentLanguage.misc.youDied2;

        __instance.deathScreen.Localize<TextOverride>(textOverride =>
        {
            textOverride.m_DualShockText = deathScreenText;
            textOverride.m_GenericText = deathScreenText;
            textOverride.m_KeyboardText = deathScreenText;
        }, path: ["YouDiedText"]);
    }
}
