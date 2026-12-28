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

        return codeMatcher
            .MatchForward(false,
                new CodeMatch(i => i.opcode == OpCodes.Ldstr && (string)i.operand == "<color=grey>"))
            .ThrowIfInvalid("I can't find the fucking location where second AddPoints is called!")
            .RemoveInstruction() // remove <color=grey>
            .Advance(-5)
            .RemoveInstructions(5) // fuck
            .Advance(2)
            .RemoveInstructions(4)
            .MatchForward(false,
                new CodeMatch(i => i.Calls(AddPointsMethodInfo)))
            .Advance(-2)
            .SetOperandAndAdvance("<color=grey>")
            .SetOperandAndAdvance("</color>")
            .InstructionEnumeration();
    }
}
