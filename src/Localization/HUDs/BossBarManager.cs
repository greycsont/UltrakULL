using System.Collections.Generic;
using HarmonyLib;
using UltrakULL.json;


namespace UltrakULL.Harmony_Patches;

[HarmonyPatch(typeof(BossBarManager))]
public static class LocalizeBossBar
{
    // Patch for CreateBossBar
    [HarmonyPrefix]
    [HarmonyPatch(nameof(BossBarManager.CreateBossBar))]
    [HarmonyPatch(nameof(BossBarManager.UpdateBossBar))]
    public static void UpdateAndUpdateBossBarPrefix(BossHealthBar bossBar)
    {
        if (LanguageManager.IsEnglish) return;
        LocalizeName(bossBar);
    }

    private static void LocalizeName(BossHealthBar bossBar)
    {
        bossBar.bossName = EnemyBios.GetName(bossBar.bossName).Or(bossBar.bossName);
    }
}
