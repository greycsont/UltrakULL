using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using static UltrakULL.json.LanguageManager;


namespace UltrakULL;


public static class LeaderboardHelper
{
    public static MethodInfo ToUpperMethodInfo = AccessTools.Method(
        typeof(LeaderboardHelper),
        nameof(LeaderboardHelper.LocalizeDifficulty),
        new[] {typeof(string)}
    );

    public static string LocalizeDifficulty(string input)
    {
        var translatedDiff = input switch
        {
            "Harmless" => CurrentLanguage.frontend.difficulty_harmless,
            "Lenient" => CurrentLanguage.frontend.difficulty_lenient,
		    "Standard" => CurrentLanguage.frontend.difficulty_standard,
		    "Violent" => CurrentLanguage.frontend.difficulty_violent,
		    "Brutal" => CurrentLanguage.frontend.difficulty_brutal,
            _ => null,
        };

        return translatedDiff.Or(input);
    }
}
