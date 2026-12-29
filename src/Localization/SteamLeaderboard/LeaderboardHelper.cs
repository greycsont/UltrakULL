using System;
using System.Reflection;
using HarmonyLib;
using static UltrakULL.json.LanguageManager;


namespace UltrakULL;


public static class LeaderboardHelper
{
    public static readonly MethodInfo ToUpperMethodInfo = AccessTools.Method(
        typeof(string),
        nameof(string.ToUpper),
        Type.EmptyTypes
    );

    public static MethodInfo LocalizeDifficultyMehodInfo = AccessTools.Method(
        typeof(LeaderboardHelper),
        nameof(LeaderboardHelper.LocalizeDifficulty),
        new[] {typeof(string)}
    );

    public static string LocalizeDifficulty(string input)
    {
        if (IsEnglish)
            return input;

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
