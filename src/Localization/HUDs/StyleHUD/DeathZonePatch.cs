using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using UnityEngine;

namespace UltrakULL;

[HarmonyPatch(typeof(DeathZone))]
public static class DeathZonePatch
{
    public static MethodInfo AddPointsMethodInfo = AccessTools.Method(
        typeof(StyleHUD),
        nameof(StyleHUD.AddPoints),
        new[] {typeof(int), typeof(string), typeof(GameObject), typeof(EnemyIdentifier), typeof(int), typeof(string), typeof(string)}
    );
    [HarmonyPatch(nameof(DeathZone.GotHit))] [HarmonyTranspiler]
    public static IEnumerable<CodeInstruction> BuildPageTranspiler(IEnumerable<CodeInstruction> instructions)
    {
        var codeMatcher = new CodeMatcher(instructions);
        return codeMatcher.InstructionEnumeration();
    }
}
