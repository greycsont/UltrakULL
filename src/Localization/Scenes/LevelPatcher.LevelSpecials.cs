using System;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UltrakULL.json;
using UnityEngine.UI;
using static UltrakULL.SceneObjects;

namespace UltrakULL;

public static partial class LevelPatcher
{
    // ===== Level-specific patches =====
    private static void PatchLevel0_1()
    {
        var hurtScreen = GetObject("Canvas", "HurtScreen");
        hurtScreen.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.prelude.prelude_first_openingCredits1,
            path: ["Text 1 Sound", "Text (1)"]);
        
        hurtScreen.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.prelude.prelude_first_openingCredits2,
            path: ["Text 2 Sound", "Text (2)"]);
    }

    private static void PatchLevel2_1()
    {
        //"Crane control" and "Test Elevators" panels in 2-1
        var stuff = GetObject("3-4 - Outdoors Arenas", "3-4 Stuff");
        
        //"Crane control"
        stuff.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.act1.act1_lustFirst_crane,
            path: ["Crane (Moveable)", "Cube (19)", "Cube", "UsableScreen New", "InteractiveScreen", "Canvas", "Background", "Text (TMP) (1)"]);

        //"Test Elevators"
        stuff.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.act1.act1_lustFirst_elevator,
            path: ["UsableScreen New", "InteractiveScreen", "Canvas", "Background", "InteractiveScreen Button", "Text (TMP)"]);
    }

    private static void PatchLevel5_3()
    {
        var rotate = GetObject("Rotated");
        rotate.Localize<TMP_Text>(LanguageManager.CurrentLanguage.levelTips.leveltips_wrathThirdBroken, 
            path: ["1 - Hallway", "Shop", "Canvas", "Background", "Main Panel", "Tip of the Day", "Panel", "Text Inset", "TipText"]);
    }

    // ===== Complex level-specific patches (Act 3) =====

    private static void PatchLevel7_2()
    {
        var gateControl1 = GetObject("Other Interiors", "9 - Tram Station", "9 Stuff", "9A", "InteractiveScreenWithStand", "InteractiveScreen", "Canvas", "Background");
        gateControl1.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.act3.act3_violenceSecond_gateControlOpen,
            path: ["A", "Opened", "Text (TMP)"]);
        gateControl1.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.act3.act3_violenceSecond_gateControlClosed,
            path: ["A", "Closed", "Text (TMP)"]);
        
        gateControl1.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.act3.act3_violenceSecond_gateControlOpen,
            path: ["B", "Opened", "Text (TMP)"]);
        gateControl1.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.act3.act3_violenceSecond_gateControlClosed,
            path: ["B", "Closed", "Text (TMP)"]);
        
        gateControl1.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.act3.act3_violenceSecond_gateControlOpen,
            path: ["C", "Opened", "Text (TMP)"]);
        gateControl1.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.act3.act3_violenceSecond_gateControlClosed,
            path: ["C", "Closed", "Text (TMP)"]);
        
        gateControl1.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.act3.act3_violenceSecond_gateControlOpen,
            path: ["D", "Opened", "Text (TMP)"]);
        gateControl1.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.act3.act3_violenceSecond_gateControlClosed,
            path: ["D", "Closed", "Text (TMP)"]);
        
        var stationControl = GetObject("Outdoors", "10 - Ambush Station", "10 Nonstuff", "InteractiveScreenWithStand", "InteractiveScreen", "Canvas", "Background");
        stationControl.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.act3.act3_violenceSecond_cartGateControlTitle,
            path: ["Text (TMP) (1)"]);
        
        stationControl.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.act3.act3_violenceSecond_cartGateControlOpen,
            path: ["Button (Open)", "Text (TMP)"]);
        
        stationControl.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.act3.act3_violenceSecond_cartGateControlClosed,
            path: ["Button (Closed)", "Text (TMP)"]);
        
        var bombMechControl = GetObject("Outdoors", "11 - Bomb Station", "11 Nonstuff", "Bomb Mechanisms", "InteractiveScreenWithStand", "InteractiveScreen", "Canvas");
        bombMechControl.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.act3.act3_violenceSecond_payloadControlTitle,
            path: ["Text (TMP)"]);
        
        bombMechControl.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.act3.act3_violenceSecond_payloadControlHell,
            path: ["Done"]);
        
        // This bs will localize the error text into `lower` too
        foreach (var tmp in FindDescendant(bombMechControl, "UsableButtons").GetComponentsInChildren<TextMeshProUGUI>(true))
        {
            tmp.Localize(LanguageManager.CurrentLanguage.act3.act3_violenceSecond_payloadControlLower);
        }

        // So we just override that mf
        bombMechControl.Localize<TextMeshProUGUI>("{0}<size=12>\n{1}".FormatWith(
            LanguageManager.CurrentLanguage.act3.act3_violenceSecond_payloadControlError1, 
            LanguageManager.CurrentLanguage.act3.act3_violenceSecond_payloadControlError2),
            path: ["UsableButtons", "Error"]);
    }

    private static void PatchLevel7_3()
    {
        var deathMarkBG = GetObject("Outdoors Areas", "8 - Upper Garden Battlefield", "8 Stuff", "Destructible Tunnel", "InteractiveScreenWithStand", "InteractiveScreen", "Canvas", "Background");
        deathMarkBG.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.act3.act3_violenceThird_becomeMarked,
            path: ["PreActivation", "Text (TMP) (1)"]);
        
        deathMarkBG.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.act3.act3_violenceThird_becomeMarkedButton,
            path: ["PreActivation", "InteractiveScreenButton", "Text (TMP)"]);
        
        deathMarkBG.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.act3.act3_violenceThird_starOfTheShow,
            path: ["PostActivation", "Text (TMP) (1)"]);

        var feedItMessage = GetObject("Canvas", "Feed It");
        feedItMessage.Localize<TextMeshProUGUI>("<color=red>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.act3.act3_violenceThird_feedIt),
            path: []);

        feedItMessage.Localize<ScrollingText>("<color=red>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.act3.act3_violenceThird_feedIt),
            path: []);
    }

    private static void PatchLevel7_4()
    {
        var canvas = GetObject("Canvas");
        canvas.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.act3.act3_violenceFourth_floodingWarning,
            path: ["Warning", "Text (TMP)"]);
        
        canvas.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.act3.act3_violenceFourth_countdownTitle,
            path: ["Countdown", "Text (TMP)"]);
    }

    private static void PatchLevel8_2()
    {
        var hub = GetObject("4 - Hub");
        hub.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.act3.act3_fraudSecond_errorResetPower,
            path: ["4 Nonstuff", "InteractiveScreen (1)", "Canvas", "Background (Off)", "Text (TMP)"]);
        
        var outOfOrder = LanguageManager.CurrentLanguage.act3.act3_fraudSecond_outOfOrder;

        var elevatorSet = GetObject("4 - Hub", "4 Nonstuff", "Elevators", "ElevatorSet");

        // "OUT OF ORDER"
        elevatorSet.Localize<TextMeshProUGUI>(outOfOrder,
            path: ["Elevator", "InteractiveScreen", "Canvas", "Background", "3 (Off)", "Text (TMP)"]);

        // "OUT\nOF\nORDER"
        elevatorSet.Localize<TextMeshProUGUI>(outOfOrder,
            path: ["ElevatorStop (2)", "InteractiveScreen (3)", "Canvas", "Background", "Text (TMP)"]);

        var elevatorSet1 = GetObject("4 - Hub", "4 Nonstuff", "Elevators", "ElevatorSet (1)");

        // "OUT OF ORDER"
        elevatorSet1.Localize<TextMeshProUGUI>(outOfOrder,
            path: ["Elevator", "InteractiveScreen", "Canvas", "Background", "4 (Off)", "Text (TMP)"]);

        // "OUT OF ORDER"
        elevatorSet1.Localize<TextMeshProUGUI>(outOfOrder,
            path: ["Elevator", "InteractiveScreen", "Canvas", "Background", "2 (Off)", "Text (TMP)"]);

        // "OUT OF ORDER"
        elevatorSet1.Localize<TextMeshProUGUI>(outOfOrder,
            path: ["Elevator", "InteractiveScreen", "Canvas", "Background", "1 (Off)", "Text (TMP)"]);

        // "OUT\nOF\nORDER"
        elevatorSet1.Localize<TextMeshProUGUI>(outOfOrder,
            path: ["ElevatorStop", "InteractiveScreen", "Canvas", "Background", "Text (TMP)"]);

        // "OUT\nOF\nORDER"
        elevatorSet1.Localize<TextMeshProUGUI>(outOfOrder,
            path: ["ElevatorStop (1)", "InteractiveScreen (1)", "Canvas", "Background", "Text (TMP)"]);

        // "OUT\nOF\nORDER"
        elevatorSet1.Localize<TextMeshProUGUI>(outOfOrder,
            path: ["ElevatorStop (2)", "InteractiveScreen (2)", "Canvas", "Background", "Text (TMP)"]);

        // "OUT\nOF\nORDER"
        elevatorSet1.Localize<TextMeshProUGUI>(outOfOrder,
            path: ["ElevatorStop (3)", "InteractiveScreen (3)", "Canvas", "Background", "Text (TMP)"]);
        
    }

    private static void PatchLevel8_3()
    {
        var office = GetObject("Pre-Space", "Rooms", "10B - Night Street", "10B Nonstuff", "Office");
        office.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.act3.act3_fraudSecond_outOfOrder,
            path: ["ElevatorSet (1)", "ElevatorStop", "InteractiveScreen", "Canvas", "Background", "Text (TMP)"],
            apply: text => text.enableAutoSizing = true);
        
        office.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.act3.act3_fraudSecond_outOfOrder,
            path: ["ElevatorSet (1)", "ElevatorStop (1)", "InteractiveScreen", "Canvas", "Background", "Text (TMP)"],
            apply: text => text.enableWordWrapping = true);
    }

    private static void PatchLevel8_4()
    {
        var canvas = GetObject("Canvas");
        canvas.Localize<TextMeshProUGUI>(
            string.Join("\n", LanguageManager.CurrentLanguage.act3.act3_fraudFourth_heightMarkerTitle.ToCharArray()),
            path: ["HeightMarkerParent", "HeightMarker", "Title"]);

        var intro = GetObject("The Intro");
        intro.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.act3.act3_fraudFourth_nope,
            path: ["3 - Upper Intro", "ElevatorSet", "Elevator", "InteractiveScreen", "Canvas", "Background", "1 (Nope)", "Text (TMP)"]);
    }

    private static void PatchLevel0_E()
    {
        var canvas = GetObject("Canvas");
        canvas.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.encore.encorePrelude_heatResistanceWarn, 
            path: ["HurtScreen", "Heat Resistance", "Warning"],
            apply: text => text.enableWordWrapping = false);

        canvas.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.encore.encorePrelude_heatResistanceText, 
            path: ["HurtScreen", "Heat Resistance", "Flavor Text"]);

        canvas.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.encore.encorePrelude_heatResistanceTitle, 
            path: ["HurtScreen", "Heat Resistance", "Meter", "Label"]);

        canvas.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.encore.encorePrelude_heatResistanceRepaired, 
            path: ["HurtScreen", "Heat Fixed", "Warning"],
            apply: text => text.enableWordWrapping = false);

        canvas.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.encore.encorePrelude_heatResistanceRepairedText, 
            path: ["HurtScreen", "Heat Fixed", "Flavor Text"]);

        canvas.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.encore.encorePrelude_heatResistanceTitle, 
            path: ["HurtScreen", "Heat Fixed", "Meter", "Label"]);
    }

    private static void PatchLevel1_E()
    {
        GetObject("11 - Skull Room").Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.encore.encoreLimbo_warningText,
            path: ["11 Nonstuff", "Room", "Cube (24)", "Canvas", "Text (TMP)"]);
    }
}
