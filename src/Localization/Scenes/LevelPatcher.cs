using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UltrakULL.json;

using static UltrakULL.SceneObjects;

namespace UltrakULL;


public static partial class LevelPatcher
{
    private static readonly Dictionary<string, List<Action>> Scenes = new()
    {
        // ===== Prelude =====
        ["Tutorial"] = [PatchTutorial],
        ["Level 0-1"] = [PatchLevel0_1],
        ["Level 0-2"] = [],
        ["Level 0-3"] = [],
        ["Level 0-4"] = [],
        ["Level 0-5"] = [],
        // ===== Act 1 =====
        ["Level 1-1"] = [PatchHellmapAct1],
        ["Level 1-2"] = [PatchHellmapAct1],
        ["Level 1-3"] = [PatchHellmapAct1],
        ["Level 1-4"] = [PatchHellmapAct1],
        ["Level 2-1"] = [PatchHellmapAct1, PatchLevel2_1],
        ["Level 2-2"] = [PatchHellmapAct1],
        ["Level 2-3"] = [PatchHellmapAct1],
        ["Level 2-4"] = [PatchHellmapAct1],
        ["Level 3-1"] = [PatchHellmapAct1],
        ["Level 3-2"] = [PatchHellmapAct1],
        // ===== Act 2 =====
        ["Level 4-1"] = [PatchHellmapAct2],
        ["Level 4-2"] = [PatchHellmapAct2],
        ["Level 4-3"] = [PatchHellmapAct2],
        ["Level 4-4"] = [PatchHellmapAct2],
        ["Level 5-1"] = [PatchHellmapAct2],
        ["Level 5-2"] = [PatchHellmapAct2],
        ["Level 5-3"] = [PatchHellmapAct2, PatchLevel5_3],
        ["Level 5-4"] = [PatchHellmapAct2],
        ["Level 6-1"] = [PatchHellmapAct2],
        ["Level 6-2"] = [PatchHellmapAct2],
        // ===== Act 3 =====
        ["Level 7-1"] = [PatchHellmapAct3],
        ["Level 7-2"] = [PatchHellmapAct3, PatchLevel7_2],
        ["Level 7-3"] = [PatchHellmapAct3, PatchLevel7_3],
        ["Level 7-4"] = [PatchHellmapAct3, PatchLevel7_4],
        ["Level 8-1"] = [PatchHellmapAct3],
        ["Level 8-2"] = [PatchHellmapAct3, PatchLevel8_2],
        ["Level 8-3"] = [PatchHellmapAct3, PatchLevel8_3],
        ["Level 8-4"] = [PatchHellmapAct3, PatchLevel8_4],
        ["Level 9-1"] = [PatchHellmapAct3],
        ["Level 9-2"] = [PatchHellmapAct3],
        // ===== Encores =====
        ["Level 0-E"] = [PatchLevel0_E],
        ["Level 1-E"] = [PatchLevel1_E],
        ["Level 2-E"] = [],
        ["Level 3-E"] = [],
        ["Level 4-E"] = [],
        ["Level 5-E"] = [],
        ["Level 6-E"] = [],
        ["Level 7-E"] = [],
        ["Level 8-E"] = [],
        ["Level 9-E"] = [],
        // ===== Secret Levels =====
        ["Level 0-S"] = [PatchLevel0_S],
        ["Level 1-S"] = [PatchLevel1_S],
        ["Level 2-S"] = [Act1Vn.PatchPrompts],
        ["Level 4-S"] = [PatchLevel4_S],
        ["Level 5-S"] = [PatchLevel5_S],
        ["Level 7-S"] = [PatchLevel7_S],
        // ===== Prime Sanctum =====
        ["Level P-1"] = [PrimeSanctum.PatchP_1],
        ["Level P-2"] = [PrimeSanctum.PatchP_2],
        ["Level P-3"] = [],
        // ===== Intermission =====
        ["Intermission1"] = [Intermission.Act1Int],
        ["Intermission2"] = [Intermission.Act2Int],
        ["EarlyAccessEnd"] = [Intermission.EarlyAccessEnd],
        // ===== Special Scene =====
        ["uk_construct"] = [SandboxLocalizer.Patch],
        ["Endless"] = [CyberGrind.PatchCg],
        ["CreditsMuseum2"] = [DevMuseum.Patch],
    };

    public static void Patch(string sceneName)
    {
        string challenge = LevelStrings.GetLevelChallenge(sceneName);
        bool isSecret = LevelStrings.IsSecretLevel(sceneName);
        string levelName = LevelStrings.LevelNameFor(sceneName);

        ResultsScreenLocalizer.PatchResultsScreen(levelName, challenge, isSecret);

        // I don't want to name it as patches cuz it's just confused with harmonypatches
        //   it's already weird so just keep it
        if (!Scenes.TryGetValue(sceneName, out var actions))
        {
            Logging.Warn("No patch defined for scene: " + sceneName);
            return;
        }

        foreach (Action action in actions)
            action?.Invoke();
    }
}
