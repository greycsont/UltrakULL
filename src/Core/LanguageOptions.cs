using System;
using System.Collections.Generic;
using System.Linq;
using SettingsMenu.Components;
using SettingsMenu.Models;
using TMPro;
using UltrakULL.json;
using UnityEngine;
using UnityEngine.Events;

namespace UltrakULL;

public static class LanguageOptions
{
    public static SettingsButtonEvent openLanguageFolderSettingsButtonEvent;
    public static SettingsItem voiceItem;
    public static SettingsItem languageItem;
    public static SettingsCategory languageSettingsCategory;

    public static void Initialize()
    {
        // The language dropdown with it's options
        languageItem = ScriptableObject.CreateInstance<SettingsItem>();
        languageItem.label = "DISPLAY LANGUAGE";
        languageItem.itemType = SettingsItemType.Dropdown;
        languageItem.dropdownType = SettingsDropdownType.List;
        languageItem.dropdownList = LanguageManager.GetAllLanguagesDisplayName();
        languageItem.valueType = SettingsMenu.Models.ValueType.Int;
        languageItem.noResetButton = true;

        voiceItem = ScriptableObject.CreateInstance<SettingsItem>();
        voiceItem.label = "VOICE LANGUAGE";
        voiceItem.itemType = SettingsItemType.Dropdown;
        voiceItem.dropdownType = SettingsDropdownType.List;
        voiceItem.dropdownList = LanguageManager.GetAllVoiceDisplayName();
        voiceItem.valueType = SettingsMenu.Models.ValueType.Int;
        voiceItem.noResetButton = true;


        // The button to open the language folder
        var folderItem = ScriptableObject.CreateInstance<SettingsItem>();
        folderItem.label = "LANGUAGE FOLDER";
        folderItem.itemType = SettingsItemType.Button;
        folderItem.buttonLabel = "OPEN";
        folderItem.noResetButton = true;

        // The fucking category
        languageSettingsCategory = ScriptableObject.CreateInstance<SettingsCategory>();
        languageSettingsCategory.title = "LANGUAGE";
        languageSettingsCategory.items = new List<SettingsItem> { languageItem, voiceItem, folderItem };
        
        var openLanguageFolderEvent = new UnityEvent();
        openLanguageFolderEvent.AddListener(() => Application.OpenURL(ConfigPaths.LanguagesDirectory));
        openLanguageFolderSettingsButtonEvent = new SettingsButtonEvent
        {
            buttonItem = folderItem,
            onClickEvent = openLanguageFolderEvent
        };
    }

}
