using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using BepInEx.Logging;
using Newtonsoft.Json;
using UltrakULL.Harmony_Patches;

using static UltrakULL.SceneObjects;

namespace UltrakULL.json;

/// <summary>
/// Loads every installed language from disk, selects the active one, and
/// notifies all subsystems (font, TMP, subtitle, texture, layout) when it changes.
///
/// Load pipeline:
///
///     InitializeManager(modVersion)
///      ├─ LoadSubtitledSourcesConfig()      embedded SubtitledSources.json -> audio replacer
///      ├─ LoadLanguages(modVersion)         fill allLanguages from disk
///      │     ├─ languages/*/language.json   (package layout, recursive; optional layout.json alongside)
///      │     └─ <legacy>.json in root      (pre-package releases, TopDirectoryOnly)
///      └─ SelectLastLanguage()              restore last-used language
///            └─ SetCurrentLanguage(...)
///                  └─ OnLanguageChanged ──► FontManager / TextMeshProFontSwap
///                                             / SubtitleLocalizer / TextureSwapper / UILayoutOverride
///
/// Order matters: allLanguages fills before SelectLastLanguage, or the last
/// language silently falls back to en-GB.
/// Fonts aren't loaded here; FontManager fills TMP_FontAsset on demand.
/// </summary>
public static class LanguageManager
{
    public static List<Lang> allLanguages = new List<Lang>();
    public static JsonFormat CurrentLanguage => CurrentTextLanguage.Json;
    public static int CurrentTextLanguageIndex = -1;
    public static Lang CurrentTextLanguage => 
        CurrentTextLanguageIndex >= 0 && CurrentTextLanguageIndex < allLanguages.Count
            ? allLanguages[CurrentTextLanguageIndex]
            : null;

    
    public static List<VoicePack> allVoicePacks = new List<VoicePack>();
    public static int CurrentVoiceIndex = -1;
    public static VoicePack CurrentVoice =>
        CurrentVoiceIndex >= 0 && CurrentVoiceIndex < allVoicePacks.Count
            ? allVoicePacks[CurrentVoiceIndex]
            : null;


    public static event Action<ValueChangedEvent<Lang>> OnLanguageChanged;

	#region Helper Properties
		public static bool IsEnglish => CurrentTextLanguage?.IsEnglish ?? true;
        public static bool IsVoiceEnglish => CurrentVoice?.IsEnglish ?? true;
		public static bool IsRightToLeft => CurrentTextLanguage?.IsRightToLeft ?? false;
        public static bool IsAngryTranslationLoaded => CurrentTextLanguage?.IsAngryTranslationLoaded ?? false;
	#endregion

	public static void InitializeManager()
    {
        LoadSubtitledSourcesConfig();
        LoadLanguages();
        SelectLastLanguage();

        void SelectLastLanguage()
        {
            int languageIndex = FindLanguageIndex(Settings.lastLanguage.Value);
            if (languageIndex != -1)
            {
                Logging.Message("Setting language to " + Settings.lastLanguage.Value);
                SetCurrentLanguage(languageIndex);
            }
            else
            {
                Logging.Message("Previous lang file is missing from disk: " + Settings.lastLanguage.Value);
                Logging.Warn("Setting language back to en-GB to avoid problems");
                Core.wasLanguageReset = true;
                SetCurrentLanguage(FindLanguageIndex("en-GB"));
            }

            int voiceIndex = FindVoiceIndex(Settings.lastVoiceLanguage.Value);
            if (voiceIndex != -1)
            {
                Logging.Message($"Setting voice to {Settings.lastVoiceLanguage.Value}");
                SetCurrentVoice(voiceIndex);
            }
            else
            {
                Logging.Warn($"missing voice on that id");
                SetCurrentVoice(0);
            }
        }   
    }

    public static void LoadLanguagesInDirectory(string path)
    {
        if (!Directory.Exists(path))
            return;

        Logging.Info($"Loading language packages from \"{path}\"");
        foreach (string file in Directory.EnumerateFiles(
                     path,
                     "language.json",
                     SearchOption.AllDirectories))
            LoadLanguageFile(file, Path.GetDirectoryName(file));
    }

    public static void LoadLanguages()
    {
        Logging.Message("Loading language files stored locally on disk...");


        // Add a english setting to the page, aka default language
        allLanguages.Add(new Lang(new JsonFormat
        {
            metadata = new Metadata
            {
                langName = "en-GB",
                langDisplayName = "English",
                langRTL = false,
                supportDubbing = true
            },
        }, packageFolder: null));

        allVoicePacks.Add(new VoicePack
        {
            Id = "en-GB",
            DisplayName = "English",
            SpeechFolder = null,
            IsEnglish = true
        });

        LoadLanguagesInDirectory(ConfigPaths.LanguagesDirectory);

        // Compatibility with releases that stored <language>.json directly in config/ultrakull.
        if (!Directory.Exists(ConfigPaths.RootDirectory))
            return;
        foreach (string file in Directory.EnumerateFiles(
                     ConfigPaths.RootDirectory,
                     "*.json",
                     SearchOption.TopDirectoryOnly))
            LoadLanguageFile(file, packageFolder: null);
    }

    private static void LoadLanguageFile(string file, string packageFolder)
    {
        Logging.Info($"Trying to load \"{file}\"");

        if (!TryLoad(file, out JsonFormat lang)
            || lang?.metadata == null
            || string.IsNullOrWhiteSpace(lang.metadata.langName))
        {
            Logging.Warn($"Skipping \"{file}\" because it is not a language file.");
            return;
        }

        string languageId = lang.metadata.langName;

        if (FindLanguageIndex(languageId) != -1)
        {
            Logging.Warn($"Skipping duplicate language \"{languageId}\" from \"{file}\".");
            return;
        }

        var langObj = new Lang(lang, packageFolder);

        allLanguages.Add(langObj);

        if (langObj.Json.metadata.supportDubbing)
        {
            allVoicePacks.Add(new VoicePack
            {
                Id = langObj.Name,
                DisplayName = langObj.DisplayName,
                SpeechFolder = langObj.SpeechFolder,
                IsEnglish = langObj.IsEnglish,
            });
        }
    }

    private static void LoadSubtitledSourcesConfig()
    {
        using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("UltrakULL.SubtitledSources.json");
        SubtitledAudioSourcesReplacer.Config = new StreamReader(stream).ReadToEnd().Deserialize<SubtitledSourcesConfig>();
    }

    private static bool TryLoad<T>(string pathName, out T file)
    {
        file = default;
        try
        {
            string jsonFile = File.ReadAllText(pathName);
            file = JsonConvert.DeserializeObject<T>(jsonFile);
            return true;
        }
        catch (Exception e)
        {
            Logging.Error($"An error occured while loading a JSON file.\n"
                + "Please use https://jsonlint.com/ to make sure your .json file is correctly formatted!\n"
                + "File: " + pathName 
                + "\nError: " + e.ToString());
            return false;
        }
    }

    private static bool SetCurrentLanguage(int index)
    {
        if (index < 0 || index >= allLanguages.Count)
        {
            Logging.Warn("No language found at index " + index);
            return false;
        }

        var lang = allLanguages[index];
        if (CurrentTextLanguageIndex == index)
        {
            Logging.Warn("Tried to switch language to " + lang.Name + " but it was already set as that!");
            return false;
        }

        var previous = CurrentTextLanguage;
        CurrentTextLanguageIndex = index;
        Logging.Message("Setting language to " + lang.Name);

        Settings.lastLanguage.Value = lang.Name;

        OnLanguageChanged?.Invoke(new ValueChangedEvent<Lang>(previous, lang));
        return true;
    }

    /// <summary>
    /// This is the API of changning language
    /// </summary>
    /// <param name="langName"></param>
    public static void TrySwitchLanguage(int index)
    {
        if (GetCurrentSceneName() != "Main Menu")
            MonoSingleton<HudMessageReceiver>.Instance?.SendHudMessage("<color=orange>Language changes will not fully take effect until the current mission is quit or restarted.</color>");

        if (SetCurrentLanguage(index))
            RefreshLiveUI();
    }

    public static void TrySwitchVoice(int index)
    {
        SetCurrentVoice(index);
    }

    public static bool SetCurrentVoice(int index)
    {
        if (index < 0 || index >= allVoicePacks.Count)
        {
            Logging.Warn($"No voice pack found at index {index}");
            return false;
        }

        if (CurrentVoiceIndex == index)
        {
            Logging.Warn($"Please don't order a bar in the bar, aka you selected same voice pack!");
            return false;
        }

        var voicePack = allVoicePacks[index];

        var previousIndex = CurrentVoiceIndex;
        CurrentVoiceIndex = index;


        Logging.Message($"Setting the voice to {CurrentVoice.DisplayName}");

        Settings.lastVoiceLanguage.Value = CurrentVoice.Id;

        return true;
    }

    /// <summary>Refreshes the UI objects that already exist in the active scene.</summary>
    private static void RefreshLiveUI()
    {
        MainPatch.Instance.RefreshCurrentScene();
    }

    public static string[] GetAllLanguagesDisplayName()
    {
        return allLanguages
            .Select(language => language.DisplayName)
            .ToArray();
    }

    public static string[] GetAllVoiceDisplayName()
    {
        return allVoicePacks
            .Select(voice => voice.DisplayName)
            .ToArray();
    }

    public static string[] GetAllLanguagesId()
    {
        return allLanguages
            .Select(language => language.Name)
            .ToArray();
    }

    public static int FindLanguageIndex(string languageId)
        => allLanguages.FindIndex(lang => lang.Name == languageId);

    public static int FindVoiceIndex(string Id)
        => allVoicePacks.FindIndex(voice => voice.Id == Id);
}
