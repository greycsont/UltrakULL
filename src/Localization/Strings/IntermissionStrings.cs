using UltrakULL.json;

using static UltrakULL.SceneObjects;

namespace UltrakULL;

public static class IntermissionStrings
{
    //In the intermission, the ▼ symbol in strings is used to denote pauses.
    //The } symbol fades in the background panel used.

    private static string act1IntermissionFirst => 
            LanguageManager.CurrentLanguage.intermission.act1_intermission_first1 + " ▼" + LanguageManager.CurrentLanguage.intermission.act1_intermission_first2 + " ▼}"
            + LanguageManager.CurrentLanguage.intermission.act1_intermission_first3 + " ▼" + LanguageManager.CurrentLanguage.intermission.act1_intermission_first4 + " ▼\n\n"
            + LanguageManager.CurrentLanguage.intermission.act1_intermission_first5 + " ▼" + LanguageManager.CurrentLanguage.intermission.act1_intermission_first6 + " ▼"
            + LanguageManager.CurrentLanguage.intermission.act1_intermission_first7 + " ▼" + LanguageManager.CurrentLanguage.intermission.act1_intermission_first8 + " ▼\n\n"
            + LanguageManager.CurrentLanguage.intermission.act1_intermission_first9 + " ▼" + LanguageManager.CurrentLanguage.intermission.act1_intermission_first10 + " ▼"
            + LanguageManager.CurrentLanguage.intermission.act1_intermission_first11 + " ▼" + LanguageManager.CurrentLanguage.intermission.act1_intermission_first12 + " ▼";
    private static string act1IntermissionSecond =>
            LanguageManager.CurrentLanguage.intermission.act1_intermission_second1 + " ▼\n\n"
            + LanguageManager.CurrentLanguage.intermission.act1_intermission_second2 + " ▼\n\n"
            + LanguageManager.CurrentLanguage.intermission.act1_intermission_second3 + " ▼"
            + LanguageManager.CurrentLanguage.intermission.act1_intermission_second4 + " ▼" + LanguageManager.CurrentLanguage.intermission.act1_intermission_second5 + " ▼"
            + LanguageManager.CurrentLanguage.intermission.act1_intermission_second4 + " ▼" + LanguageManager.CurrentLanguage.intermission.act1_intermission_second4 + " ▼\n"
            + LanguageManager.CurrentLanguage.intermission.act1_intermission_second6 + " ▼\n" + LanguageManager.CurrentLanguage.intermission.act1_intermission_second7 + " ▼"
            + LanguageManager.CurrentLanguage.intermission.act1_intermission_second8 + " ▼" + LanguageManager.CurrentLanguage.intermission.act1_intermission_second9 + " ▼\n\n"
            + LanguageManager.CurrentLanguage.intermission.act1_intermission_second10 + " ▼" + LanguageManager.CurrentLanguage.intermission.act1_intermission_second11 + " ▼";
    private static string act1IntermissionThird =>
            LanguageManager.CurrentLanguage.intermission.act1_intermission_third1 + " ▼" + LanguageManager.CurrentLanguage.intermission.act1_intermission_third2 + " ▼"
            + LanguageManager.CurrentLanguage.intermission.act1_intermission_third3 + " ▼\n\n"
            + LanguageManager.CurrentLanguage.intermission.act1_intermission_third4 + " ▼" + LanguageManager.CurrentLanguage.intermission.act1_intermission_third5 + " ▼";

    private static string act2IntermissionFirst =>
            LanguageManager.CurrentLanguage.intermission.act2_intermission_first1 + " ▼" + LanguageManager.CurrentLanguage.intermission.act2_intermission_first2 + " ▼"
            + LanguageManager.CurrentLanguage.intermission.act2_intermission_first3 + " ▼" + LanguageManager.CurrentLanguage.intermission.act2_intermission_first4 + " ▼"
            + LanguageManager.CurrentLanguage.intermission.act2_intermission_first5 + " ▼" + LanguageManager.CurrentLanguage.intermission.act2_intermission_first6 + " ▼"
            + "}\n\n"

            + LanguageManager.CurrentLanguage.intermission.act2_intermission_first7 + " ▼" + LanguageManager.CurrentLanguage.intermission.act2_intermission_first8
            + " ▼" + LanguageManager.CurrentLanguage.intermission.act2_intermission_first9 + " ▼\n\n"

            + LanguageManager.CurrentLanguage.intermission.act2_intermission_first10 + " ▼";
    private static string act2IntermissionSecond =>
            LanguageManager.CurrentLanguage.intermission.act2_intermission_second1 + " ▼}" + LanguageManager.CurrentLanguage.intermission.act2_intermission_second2 + " ▼"
            + LanguageManager.CurrentLanguage.intermission.act2_intermission_second3 + " ▼" + LanguageManager.CurrentLanguage.intermission.act2_intermission_second4 + " ▼"
            + LanguageManager.CurrentLanguage.intermission.act2_intermission_second5 + " ▼\n\n"

            + LanguageManager.CurrentLanguage.intermission.act2_intermission_second6 + " ▼" + LanguageManager.CurrentLanguage.intermission.act2_intermission_second7
            + " ▼" + LanguageManager.CurrentLanguage.intermission.act2_intermission_second8 + " ▼\n\n"

            + LanguageManager.CurrentLanguage.intermission.act2_intermission_second9 + " ▼\n\n"

            + LanguageManager.CurrentLanguage.intermission.act2_intermission_second10 + " ▼" + LanguageManager.CurrentLanguage.intermission.act2_intermission_second11 + " ▼";
    private static string act2IntermissionThird =>
        LanguageManager.CurrentLanguage.intermission.act2_intermission_third1 + " ▼}" + LanguageManager.CurrentLanguage.intermission.act2_intermission_third2
            + " ▼\n\n"

            + LanguageManager.CurrentLanguage.intermission.act2_intermission_third3 
            + " ▼\n\n" 
            
            + LanguageManager.CurrentLanguage.intermission.act2_intermission_third4 + " ▼"
            + LanguageManager.CurrentLanguage.intermission.act2_intermission_third5 + " ▼" + LanguageManager.CurrentLanguage.intermission.act2_intermission_third6 + " ▼"
            + LanguageManager.CurrentLanguage.intermission.act2_intermission_third7 + " ▼\n\n"

            + LanguageManager.CurrentLanguage.intermission.act2_intermission_third8 + " ▼" + LanguageManager.CurrentLanguage.intermission.act2_intermission_third9 + " ▼" +
            LanguageManager.CurrentLanguage.intermission.act2_intermission_third10 + "▼";

    private static string act2IntermissionFourth =>
            LanguageManager.CurrentLanguage.intermission.act2_intermission_fourth1 + " ▼" + LanguageManager.CurrentLanguage.intermission.act2_intermission_fourth2
            + " ▼\n\n"
            + LanguageManager.CurrentLanguage.intermission.act2_intermission_fourth3 + " ▼" + LanguageManager.CurrentLanguage.intermission.act2_intermission_fourth4

            + " ▼\n\n" + LanguageManager.CurrentLanguage.intermission.act2_intermission_fourth5 + " ▼\n\n"

            + LanguageManager.CurrentLanguage.intermission.act2_intermission_fourth6 + " ▼" + LanguageManager.CurrentLanguage.intermission.act2_intermission_fourth7 + " ▼"
            + LanguageManager.CurrentLanguage.intermission.act2_intermission_fourth8 + " \n\n"

            + LanguageManager.CurrentLanguage.intermission.act2_intermission_fourth9 + " ▼" + LanguageManager.CurrentLanguage.intermission.act2_intermission_fourth10 + " ▼"
            + LanguageManager.CurrentLanguage.intermission.act2_intermission_fourth11 + " ▼" + LanguageManager.CurrentLanguage.intermission.act2_intermission_fourth12 + " ▼\n\n"

            + LanguageManager.CurrentLanguage.intermission.act2_intermission_fourth13 + " ▼";
    private static string act2IntermissionFifth =>
            LanguageManager.CurrentLanguage.intermission.act2_intermission_fifth1 + " ▼\n\n"
            + LanguageManager.CurrentLanguage.intermission.act2_intermission_fifth2 + " ▼" + LanguageManager.CurrentLanguage.intermission.act2_intermission_fifth3 + " ▼\n\n"

            + "...▼\n\n"

            + LanguageManager.CurrentLanguage.intermission.act2_intermission_fifth4 + " ▼\n\n"

            + LanguageManager.CurrentLanguage.intermission.act2_intermission_fifth5 + " ▼" + LanguageManager.CurrentLanguage.intermission.act2_intermission_fifth6 + " ▼";
    private static string act2IntermissionSixth =>
            LanguageManager.CurrentLanguage.intermission.act2_intermission_sixth1
            + " ▼\n\n" + LanguageManager.CurrentLanguage.intermission.act2_intermission_sixth2 + " ▼" + LanguageManager.CurrentLanguage.intermission.act2_intermission_sixth3
            + " ▼";

    public static string GetIntermissionString(string inputString)
    {
        string currentLevel = GetCurrentSceneName();

        //Act 2-S is being treated as an intermission. However as it's by far the most text-heavy area in the game, will redirect it to another
        //file for organisation's sake, at least for the time being.
        if (currentLevel == "Level 2-S")
        {
            return Act1Vn.GetNextString(inputString);
        }

        //Act 1 intermission
        if (currentLevel == "Intermission1")
        {
            //Paragraph 1
            if (inputString.Contains("Disgrace")) { return act1IntermissionFirst; }

            //Paragraph 2
            if (inputString.Contains("24")) { return act1IntermissionSecond; }

            //Paragraph 3
            if (inputString.Contains("gospel")) { return act1IntermissionThird; }
        }

        //Act 2 intermission
        if(currentLevel == "Intermission2")
        {
            //1 P1
            if (inputString.Contains("Silence")) { return act2IntermissionFirst; }

            if (inputString.Contains("The supposed")) { return act2IntermissionSecond; }

            if (inputString.Contains("Death stains")) { return act2IntermissionThird; }

            if (inputString.Contains("B-but")) { return act2IntermissionFourth; }

            if (inputString.Contains("matter of hours")) { return act2IntermissionFifth; }

            if (inputString.Contains("Bereft")) { return act2IntermissionSixth ; }
        }

        Logging.Warn("Unknown intermission string:\n" + inputString);
        return inputString;
    }
}
