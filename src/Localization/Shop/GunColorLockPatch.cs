using HarmonyLib;
using System.Collections.Generic;
using System.Reflection.Emit;
using UltrakULL.json;

namespace UltrakULL;

[NeedRework]
[HarmonyPatch(typeof(GunColorLock), "OnEnable")]
public class GunColorLockPatch
{
    static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        foreach (var code in instructions)
        {
            if (code.opcode == OpCodes.Ldstr && (string)code.operand == "<color=#FF4343>P</color>")
            {
                code.operand = $"<color=#FF4343>{LanguageManager.CurrentLanguage.shop.shop_moneyCount}</color>";
            }

            if (code.opcode == OpCodes.Ldstr && (string)code.operand == "<color=red>1,000,000 P</color>")
            {
                code.operand = $"<color=red>1,000,000 {LanguageManager.CurrentLanguage.shop.shop_moneyCount}</color>";
            }

            yield return code;
        }
    }
}
