using System.Text.RegularExpressions;
using UltrakULL.json;

namespace UltrakULL;

public static class StyleBonusStrings
{
    // Single entry point for StyleHUD.GetLocalizedName. Returns the localized style text, or null to
    // let the game keep its original. An empty string from the id-dictionary intentionally hides the
    // bonus, so it is passed through as-is (only the display-name path treats empty as "not found").
    public static string GetLocalizedStyle(string id, bool inGameDict)
    {
        string result = inGameDict ? GetStyleBonusDictionary(id) : GetTranslatedStyleBonus(id);

        if (string.IsNullOrEmpty(result))
            return inGameDict ? result : null;

        if (string.IsNullOrEmpty(Regex.Replace(result, "<.*?>", "").Trim()))
            return null;

        return result;
    }

    private static string GetStyleBonusDictionary(string inputBonus)
    {
        switch (inputBonus)
        {
            case "ultrakill.airslam":
                return "<color=#00ffff>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_airslam);
            case "ultrakill.airshot":
                return "<color=#00ffff>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_airshot);
            case "ultrakill.attripator":
                return "<color=#00ffff>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_attraptor);
            case "ultrakill.arsenal":
                return "<color=#00ffff>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_arsenal);
            case "ultrakill.bigheadshot":
                return LanguageManager.CurrentLanguage.style.style_bigheadshot;
            case "ultrakill.bigkill":
                return LanguageManager.CurrentLanguage.style.style_bigkill;
            case "ultrakill.bigfistkill":
                return LanguageManager.CurrentLanguage.style.style_bigfistkill;
            case "ultrakill.bipolar":
                return LanguageManager.CurrentLanguage.style.style_bipolar;
            case "ultrakill.cannonballed":
                return LanguageManager.CurrentLanguage.style.style_cannonballed;
            case "ultrakill.cannonballedfrombounce":
                return "<color=green>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_cannonballedfrombounce);
            case "ultrakill.cannonboost":
                return "<color=green>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_cannonboost);
            case "ultrakill.catapulted":
                return "<color=#00ffff>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_catapulted);
            case "ultrakill.chargeback":
                return LanguageManager.CurrentLanguage.style.style_chargeback;
            case "ultrakill.compressed":
                return LanguageManager.CurrentLanguage.style.style_compressed;
            case "ultrakill.criticalpunch":
                return LanguageManager.CurrentLanguage.style.style_criticalpunch;
            case "ultrakill.disrespect":
                return LanguageManager.CurrentLanguage.style.style_disrespect;
            case "ultrakill.doublekill":
                return "<color=orange>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_doublekill);
            case "ultrakill.downtosize":
                return "<color=#00ffff>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_downtosize);
            case "ultrakill.drillpunch":
                return "<color=green>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_drillpunch);
            case "ultrakill.drillpunchkill":
                return "<color=green>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_drillpunchkill);
            case "ultrakill.enraged":
                return "<color=red>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_enraged);
            case "ultrakill.exploded":
                return LanguageManager.CurrentLanguage.style.style_exploded;
            case "ultrakill.finishedoff":
                return "<color=#00ffff>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_finishedoff);
            case "ultrakill.fireworks":
                return "<color=#00ffff>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_fireworks);
            case "ultrakill.fireworksweak":
                return "<color=#00ffff>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_fireworksweak);
            case "ultrakill.fistfullofdollar":
                return "<color=#00ffff>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_fistfulofdollar);
            case "ultrakill.fried":
                return LanguageManager.CurrentLanguage.style.style_fried;
            case "ultrakill.friendlyfire":
                return LanguageManager.CurrentLanguage.style.style_friendlyfire;
            case "ultrakill.groundslam":
                return LanguageManager.CurrentLanguage.style.style_groundslam;
            case "ultrakill.halfoff":
                return "<color=#00ffff>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_halfoff);
            case "ultrakill.hammerhitgreen":
                return LanguageManager.CurrentLanguage.style.style_hammerHitGreen;
            case "ultrakill.hammerhitheavy":
                return LanguageManager.CurrentLanguage.style.style_hammerHitHeavy;
            case "ultrakill.hammerhitred":
                return LanguageManager.CurrentLanguage.style.style_hammerHitRed;
            case "ultrakill.hammerhityellow":
                return LanguageManager.CurrentLanguage.style.style_hammerHitYellow;
            case "ultrakill.headshot":
                return LanguageManager.CurrentLanguage.style.style_headshot;
            case "ultrakill.headshotcombo":
                return "<color=#00ffff>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_headshotcombo);
            case "ultrakill.homerun":
                return LanguageManager.CurrentLanguage.style.style_homerun;
            case "ultrakill.iconoclasm":
                return LanguageManager.CurrentLanguage.style.style_iconoclasm;
            case "ultrakill.instakill":
                return "<color=green>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_instakill);
            case "ultrakill.insurrknockdown":
                return "<color=green>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_insurrknockdown);
            case "ultrakill.interruption":
                return "<color=green>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_interruption);
            case "ultrakill.kill":
                return LanguageManager.CurrentLanguage.style.style_kill;
            case "ultrakill.landyours":
                return LanguageManager.CurrentLanguage.style.style_landyours;
            case "ultrakill.lightningbolt":
                return "<color=green>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_lightningbolt);
            case "ultrakill.limbhit":
                return LanguageManager.CurrentLanguage.style.style_limbshot;
            case "ultrakill.mauriced":
                return LanguageManager.CurrentLanguage.style.style_mauriced;
            case "ultrakill.multikill":
                return "<color=orange>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_multikill);
            case "ultrakill.nailbombed":
                return LanguageManager.CurrentLanguage.style.style_nailbombed;
            case "ultrakill.nailbombedalive":
                return "<color=grey>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_nailbombed);
            case "ultrakill.overkill":
                return LanguageManager.CurrentLanguage.style.style_overkill;
            case "ultrakill.parry":
                return "<color=green>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_parry);
            case "ultrakill.projectileboost":
                return "<color=green>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_projectileboost);
            case "ultrakill.quickdraw":
                return "<color=#00ffff>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_quickdraw);
            case "ultrakill.ricoshot":
                return "<color=#00ffff>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_ricoshot);
            case "ultrakill.secret":
                return "<color=#00ffff>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_secret);
            case "ultrakill.serve":
                return "<color=#00ffff>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_served);
            case "ultrakill.strike":
                return "<color=#00ffff>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_strike);
            case "ultrakill.splattered":
                return LanguageManager.CurrentLanguage.style.style_splattered;
            case "ultrakill.triplekill":
                return "<color=orange>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_triplekill);
            case "ultrakill.rocketreturn":
                return "<color=#00ffff>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_rocketreturn );
            case "ultrakill.roundtrip":
                return "<color=green>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_roundtrip);
            case "ultrakill.terminalvelocity":
                return LanguageManager.CurrentLanguage.style.style_terminalvelocity;
            case "ultrakill.heartbreak":
                return LanguageManager.CurrentLanguage.style.style_heartbreak;
            case "ultrakill.insurrstomp":
                return LanguageManager.CurrentLanguage.style.style_stomped;
            case "ultrakill.drillhit":
                return "";
            case "ultrakill.hammerhit":
                return "";
            case "ultrakill.firehit":
                return "";
            case "ultrakill.shotgunhit":
                return "";
            case "ultrakill.nailhit":
                return "";
            case "ultrakill.explosionhit":
                return "";
            case "ultrakill.zapperhit":
                return "";
            case "":
                return "";
            default:
                Logging.Warn("Missing style translation: " + inputBonus);
                return null;
        }
    }

    private static string GetStyleBonus(string inputBonus)
    {
        string text = Regex.Replace(inputBonus, "<[^>]*>", "");
        switch (text)
        {
            case "CONDUCTOR":
                return "<color=#00FFFF>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_conductor);
            case "CRUSHED":
                return LanguageManager.CurrentLanguage.style.style_crushed;
            case "FALL":
                return LanguageManager.CurrentLanguage.style.style_fall;
            case "FRIED":
                return LanguageManager.CurrentLanguage.style.style_fried;
            case "GROOVY":
                return LanguageManager.CurrentLanguage.style.style_groovy;
            case "GUARD BREAK":
                return "<color=green>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_guardbreak);
            case "HEAVY LIGHT":
                return LanguageManager.CurrentLanguage.style.style_heavylight;
            case "MINCED":
                return LanguageManager.CurrentLanguage.style.style_minced;
            case "NO-NO":
                return LanguageManager.CurrentLanguage.style.style_nono;
            case "OUT OF BOUNDS":
                return LanguageManager.CurrentLanguage.style.style_outofbounds;
            case "RE-NO-NO":
                return LanguageManager.CurrentLanguage.style.style_renono;
            case "PANCAKED":
                return LanguageManager.CurrentLanguage.style.style_pancaked;
            case "RICOSHOT":
                return LanguageManager.CurrentLanguage.style.style_ricoshot;
            case "ROADKILL":
                return LanguageManager.CurrentLanguage.style.style_roadkill;
            case "SCREWED":
                return LanguageManager.CurrentLanguage.style.style_screwed;
            case "SHREDDED":
                return LanguageManager.CurrentLanguage.style.style_shredded;
            case "SLIPPED":
                return LanguageManager.CurrentLanguage.style.style_slipped;
            case "TRAMPLED":
                return LanguageManager.CurrentLanguage.style.style_trampled;
            case "UNCHAINEDSAW":
                return LanguageManager.CurrentLanguage.style.style_unchainedsaw;
            case "OSHA VIOLATION":
                return LanguageManager.CurrentLanguage.style.style_oshaviolation;
            case "why are you even spawning enemies here":
                return LanguageManager.CurrentLanguage.style.style_why;
            case "BOILED":
                return LanguageManager.CurrentLanguage.style.style_boiled;
            case "FOR THEE":
                return LanguageManager.CurrentLanguage.style.style_forthee;
            case "LOST":
                return LanguageManager.CurrentLanguage.style.style_lost;
            case "LONG WAY DOWN":
                return LanguageManager.CurrentLanguage.style.style_longwaydown;
            case "M.A.D.":
                return LanguageManager.CurrentLanguage.style.style_m_a_d;
            case "TRASHED":
                return LanguageManager.CurrentLanguage.style.style_trashed;
            case "ENVIROKILL":
                return LanguageManager.CurrentLanguage.style.style_envirokill;
            case "SCRONGLED":
                return LanguageManager.CurrentLanguage.style.style_scrongled;
            case "SCRONGBONGLED":
                return LanguageManager.CurrentLanguage.style.style_scrongbongled;
            case "SCRINDONGULODED":
                return LanguageManager.CurrentLanguage.style.style_scrindonguloded;
            case "ZAPPED":
                return LanguageManager.CurrentLanguage.style.style_zapped;
            case "BISHOP CAPTURE":
                return "<color=green>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_bishopcapture);
            case "BISHOP PROMOTION":
                return "<color=green>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_bishoppromo);
            case "BLACK WINS":
                return "<color=orange>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_blackwins);
            case "BONGCLOUD":
                return "<color=green>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_bongcloud );
            case "CASTLED":
                return "<color=#00FFFF>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_castled);
            case "EN PASSANT":
                return "<color=#00FFFF>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_enpassant);
            case "FOOLS MATE":
                return "<color=green>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_foolsmate);
            case "KNIGHT CAPTURE":
                return "<color=green>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_knightcapture);
            case "KNIGHT PROMOTION":
                return "<color=green>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_knightpromo);
            case "PAWN CAPTURE":
                return LanguageManager.CurrentLanguage.style.style_pawncapture;
            case "QUEEN CAPTURE":
                return "<color=red>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_queencapture);
            case "QUEEN PROMOTION":
                return "<color=green>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_queenpromo);
            case "ROOK CAPTURE":
                return "<color=orange>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_rookcapture);
            case "ROOK PROMOTION":
                return "<color=green>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_rookpromo);
            case "STOP HITTING YOURSELF":
                return "<color=red>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_stophitting);
            case "ULTRAVICTORY":
                return "<color=red>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_ultravictory);
            case "WHITE WINS":
                return "<color=orange>{0}</color>".FormatWith(LanguageManager.CurrentLanguage.style.style_whitewins);
            case "LOST IN SPACE":
                return LanguageManager.CurrentLanguage.style.style_lostinspace;
            case "STARSTRUCK":
                return LanguageManager.CurrentLanguage.style.style_starstruck;
            case "GONE SWIMMING":
                return LanguageManager.CurrentLanguage.style.style_goneswimming;
            case "RAISON D'ETRE":
                return LanguageManager.CurrentLanguage.style.style_raIsondetre;
            case "":
                return "";
            default:
                Logging.Warn("Missing style translation: " + text);
                return null;
        }
    }

    private static string GetTranslatedStyleBonus(string inputBonus)
    {
        string styleBonus = GetStyleBonus(inputBonus);
        if (styleBonus == null)
            return null;

        string colorOpen = "";
        string colorClose = "";

        var match = Regex.Match(inputBonus, @"<color=([^>]+)>");
        if (match.Success)
        {
            colorOpen = match.Value;
            colorClose = "</color>";
        }

        if (styleBonus.Contains("<color="))
            return styleBonus;

        return colorOpen + styleBonus + colorClose;
    }

    // The style_weaponxxxxx should have a placeholder for formatting
    //   but not now ahhhhhhhhhh
    public static string GetWeaponFreshness(StyleFreshnessState weaponState)
    {
        switch ((int)weaponState)
        {
            case 0:
                return "{0}: 1.50x".FormatWith(LanguageManager.CurrentLanguage.style.style_weaponFresh);
            case 1:
                return "{0}: 1.00x".FormatWith(LanguageManager.CurrentLanguage.style.style_weaponUsed);
            case 2:
                return "{0}: 0.50x".FormatWith(LanguageManager.CurrentLanguage.style.style_weaponStale);
            case 3:
                return "{0}: 0.00x".FormatWith(LanguageManager.CurrentLanguage.style.style_weaponDull);
            default:
                Logging.Warn("Missing weapon states detected");
                return null;
        }
    }
}
