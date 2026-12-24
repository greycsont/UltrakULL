using HarmonyLib;
using UltrakULL.json;

namespace UltrakULL.Harmony_Patches.AudioSwaps;

// Rebind scene audio after checkpoint restarts.
[HarmonyPatch(typeof(NewMovement))]
public class RespawnAudioFixer
{
    // Wait a minute why tf uses Threading.Task.Task.Delay, and as same as f Main.cs
    [HarmonyPatch(nameof(NewMovement.Respawn))] [HarmonyPostfix]
    public static async void Respawn_SwapperFix()
    {
        if (LanguageManager.IsEnglish && LanguageManager.IsVoiceEnglish) return;

        await System.Threading.Tasks.Task.Delay(500);
        SubtitledAudioSourcesReplacer.ReplaceSubsAndAudio();
    }
}
