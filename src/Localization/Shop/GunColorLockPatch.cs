using HarmonyLib;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using UltrakULL.json;

namespace UltrakULL;

[HarmonyPatch(typeof(GunColorLock))]
public class GunColorLockPatch
{
    public static readonly MethodInfo LocalizeMoneyTextMethodInfo = AccessTools.Method(
        typeof(GunColorLockPatch),
        nameof(LocalizeMoneyText)
    );

    [HarmonyPatch(nameof(GunColorLock.OnEnable))] [HarmonyTranspiler]
    public static IEnumerable<CodeInstruction> OnEnableTranspiler(IEnumerable<CodeInstruction> instructions)
    {
        var codeMatcher = new CodeMatcher(instructions);

        return codeMatcher.MatchForward(false,
            new CodeMatch(i => i.opcode == OpCodes.Ldstr && (string)i.operand == "<color=red>1,000,000 P</color>"))
        .Advance(1)
        .Insert(new CodeInstruction(OpCodes.Call, LocalizeMoneyTextMethodInfo))
        .MatchForward(false,
            new CodeMatch(i => i.opcode == OpCodes.Ldstr && (string)i.operand == "1,000,000 <color=#FF4343>P</color>"))
        .Advance(1)
        .Insert(new CodeInstruction(OpCodes.Call, LocalizeMoneyTextMethodInfo))
        .InstructionEnumeration();
    }

    private static string LocalizeMoneyText(string input)
    {
        if (LanguageManager.IsEnglish)
            return input;

        var translatedMoneyText = input switch
        {
            "1,000,000 <color=#FF4343>P</color>" =>
                $"1,000,000 <color=#FF4343>{LanguageManager.CurrentLanguage.shop.shop_moneyCount}</color>",
            "<color=red>1,000,000 P</color>" =>
                $"<color=red>1,000,000 {LanguageManager.CurrentLanguage.shop.shop_moneyCount}</color>",
            _ => null
        };

        return translatedMoneyText.Or(input);
    }
}
