using System;
using System.IO;
using HarmonyLib;
using UltrakULL.audio;
using UltrakULL.json;
using UnityEngine;


namespace UltrakULL.Harmony_Patches.AudioSwaps;

[HarmonyPatch(typeof(Mandalore), "Start")]
public static class MandaloreAudioSwap
{
    [HarmonyPostfix]
    public static void Mandalore_AudioSwap(Mandalore __instance)
    {
        if (Settings.activeDubbing.Value == false || LanguageManager.IsVoiceEnglish)
            return;

        AudioSwapper.WhenReady(() => ApplyAudioSwap(__instance));
    }

    private static void ApplyAudioSwap(Mandalore __instance)
    {
        if (__instance == null)
            return;

        //Mandalore uses an array for MandaloreVoice. voices[0] = Mandalore, voices[1] = Owl.
        //NOTE - both audio files for Manda & Owl play at the SAME TIME, so each file needs the
        //relevant period of silence before/after speaking.
            string mandaloreFolder = Path.Combine(AudioSwapper.SpeechFolder, "mandalore");

            //Attack 1 (Full auto)
            __instance.voiceFull = AudioSwapper.SwapClipWithFile(__instance.voiceFull, Path.Combine(mandaloreFolder, "mandaloreFullAuto"));

            //Attack 2 (Fuller auto)
            __instance.voiceFuller = AudioSwapper.SwapClipWithFile(__instance.voiceFuller, Path.Combine(mandaloreFolder, "mandaloreFullerAuto"));

            //Phase change 1 (speed increase)
            __instance.voices[0].secondPhase = AudioSwapper.SwapClipWithFile(__instance.voices[0].secondPhase, Path.Combine(mandaloreFolder, "mandalorePhaseChange1Manda"));
            __instance.voices[1].secondPhase = AudioSwapper.SwapClipWithFile(__instance.voices[1].secondPhase, Path.Combine(mandaloreFolder, "mandalorePhaseChange1Owl"));

            //Phase change 2 (max speed)
            __instance.voices[0].thirdPhase = AudioSwapper.SwapClipWithFile(__instance.voices[0].thirdPhase, Path.Combine(mandaloreFolder, "mandalorePhaseChange2Manda"));
            __instance.voices[1].thirdPhase = AudioSwapper.SwapClipWithFile(__instance.voices[1].thirdPhase, Path.Combine(mandaloreFolder, "mandalorePhaseChange2Owl"));

            //Phase change 3 (sanded)
            __instance.voices[0].finalPhase = AudioSwapper.SwapClipWithFile(__instance.voices[0].finalPhase, Path.Combine(mandaloreFolder, "mandalorePhaseChangeFinalManda"));
            __instance.voices[1].finalPhase = AudioSwapper.SwapClipWithFile(__instance.voices[1].finalPhase, Path.Combine(mandaloreFolder, "mandalorePhaseChangeFinalOwl"));

            //Defeated
            __instance.voices[0].death = AudioSwapper.SwapClipWithFile(__instance.voices[0].death, Path.Combine(mandaloreFolder, "mandaloreDefeatedManda"));
            __instance.voices[1].death = AudioSwapper.SwapClipWithFile(__instance.voices[1].death, Path.Combine(mandaloreFolder, "mandaloreDefeatedOwl"));

            //Respawn taunts
            AudioClip[] mandaloreTauntManda = __instance.voices[0].taunts;
            AudioClip[] mandaloreTauntOwl = __instance.voices[1].taunts;

            string[] mandaTauntLines =
            {
                "mandaloreTaunt_YouCannotImagine",
                "mandaloreTaunt_What",
                "mandaloreTaunt_HoldStill"
            };

            string[] owlTauntLines =
            {
                "mandaloreTaunt_ImGonnaShootThem",
                "mandaloreTaunt_WhyAreWeInThePast",
                "mandaloreTaunt_ImGonnaPoisonYou",
            };

            int minLength = Math.Min(mandaloreTauntManda.Length, Math.Min(mandaloreTauntOwl.Length, mandaTauntLines.Length));
            for (int x = 0; x < minLength; x++)
            {
                switch (x)
                {
                    case 1:
                        mandaloreTauntOwl[x] = AudioSwapper.SwapClipWithFile(mandaloreTauntOwl[x], Path.Combine(mandaloreFolder, owlTauntLines[x]));
                        break;
                    case 3:
                        mandaloreTauntManda[x] = AudioSwapper.SwapClipWithFile(mandaloreTauntManda[x], Path.Combine(mandaloreFolder, mandaTauntLines[x]));
                        break;
                    default:
                        mandaloreTauntManda[x] = AudioSwapper.SwapClipWithFile(mandaloreTauntManda[x], Path.Combine(mandaloreFolder, mandaTauntLines[x]));
                        mandaloreTauntOwl[x] = AudioSwapper.SwapClipWithFile(mandaloreTauntOwl[x], Path.Combine(mandaloreFolder, owlTauntLines[x]));
                        break;
                }
        }
    }
}
