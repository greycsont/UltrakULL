using System;
using System.Collections.Generic;
using TMPro;
using UltrakULL.Harmony_Patches;
using UltrakULL.json;
using UnityEngine;
using UnityEngine.InputSystem.HID;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

using static UltrakULL.SceneObjects;

namespace UltrakULL;

public static partial class Options
{

    static public void PatchGraphicsOptions(GameObject optionsMenu)
    {
        //Graphics options
        GameObject graphicsContent = FindDescendant(optionsMenu, "Scroll Rect", "Contents");

        //--GENERAL--
        graphicsContent.Localize<TextMeshProUGUI>("--{0}--".FormatWith(LanguageManager.CurrentLanguage.options.category_general), path: ["-- General --", "Text"]);

        graphicsContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.graphics_resolution, path: ["Resolution", "Text"]);

        graphicsContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.graphics_fullscreen, path: ["Fullscreen", "Text"]);

        graphicsContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.graphics_maxFps, path: ["Target Framerate", "Text"]);

        GameObject fpsObject = FindDescendant(graphicsContent, "Target Framerate", "Dropdown(Clone)");
        TMP_Dropdown fpsDropdown = fpsObject.GetComponent<TMP_Dropdown>();
        List<TMP_Dropdown.OptionData> fpsDropdownListText = fpsDropdown.options;
        fpsDropdownListText[0].Localize(LanguageManager.CurrentLanguage.options.graphics_maxFpsNone);
        fpsDropdownListText[1].Localize(LanguageManager.CurrentLanguage.options.graphics_maxFps2x);

        graphicsContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.graphics_vsync, path: ["VSync", "Text"]);

        graphicsContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.graphics_fieldOfVision, path: ["Field of View", "Text"]);

        graphicsContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.graphics_gamma, path: ["Gamma (Brightness)", "Text"]);

        graphicsContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.graphics_useFallbackShaders, path: ["Use Fallback Shaders (Requires Reload)", "Text"]);

        //-- PSX --
        graphicsContent.Localize<TextMeshProUGUI>(
            "-- {0} --\n<size=16>{1}</size>".FormatWith(
                LanguageManager.CurrentLanguage.options.graphics_filters,
                LanguageManager.CurrentLanguage.options.graphics_filtersDescription),
            path: ["-- PSX --", "Text"]);


        graphicsContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.graphics_pixelisation, path: ["Downscaling", "Text"]);

        GameObject resolution = FindDescendant(graphicsContent, "Downscaling", "Dropdown(Clone)");
        TMP_Dropdown resolutionDropdown = resolution.GetComponent<TMP_Dropdown>();
        List<TMP_Dropdown.OptionData> resolutionDropdownListText = resolutionDropdown.options;

        resolutionDropdownListText[0].Localize(LanguageManager.CurrentLanguage.options.graphics_pixelisationNone);
        resolutionDropdownListText[1].Localize(LanguageManager.CurrentLanguage.options.graphics_pixelisation720p);
        resolutionDropdownListText[2].Localize(LanguageManager.CurrentLanguage.options.graphics_pixelisation480p);
        resolutionDropdownListText[3].Localize(LanguageManager.CurrentLanguage.options.graphics_pixelisation360p);
        resolutionDropdownListText[4].Localize(LanguageManager.CurrentLanguage.options.graphics_pixelisation240p);
        resolutionDropdownListText[5].Localize(LanguageManager.CurrentLanguage.options.graphics_pixelisation144p);
        resolutionDropdownListText[6].Localize(LanguageManager.CurrentLanguage.options.graphics_pixelisation36p);


        graphicsContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.graphics_dithering, path: ["Dithering", "Text"]);

        SliderValueToText ditheringSlider = FindDescendant(graphicsContent, "Dithering", "Slider Button(Clone)", "Slider", "Text").GetComponentInChildren<SliderValueToText>();
        ditheringSlider.ifMin = LanguageManager.CurrentLanguage.options.graphics_ditheringMinimum;

        graphicsContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.graphics_textureWarping, path: ["Texture Warping", "Text"]);

        graphicsContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.graphics_vertexWarping, path: ["Vertex Warping", "Text"]);

        GameObject vertexWarping = FindDescendant(graphicsContent, "Vertex Warping", "Dropdown(Clone)");
        TMP_Dropdown vertexWarpingDropdown = vertexWarping.GetComponent<TMP_Dropdown>();
        List<TMP_Dropdown.OptionData> vertexWarpingDropdownListText = vertexWarpingDropdown.options;

        vertexWarpingDropdownListText[0].Localize(LanguageManager.CurrentLanguage.options.graphics_vertexWarpingNone);
        vertexWarpingDropdownListText[1].Localize(LanguageManager.CurrentLanguage.options.graphics_vertexWarpingLight);
        vertexWarpingDropdownListText[2].Localize(LanguageManager.CurrentLanguage.options.graphics_vertexWarpingMedium);
        vertexWarpingDropdownListText[3].Localize(LanguageManager.CurrentLanguage.options.graphics_vertexWarpingStrong);
        vertexWarpingDropdownListText[4].Localize(LanguageManager.CurrentLanguage.options.graphics_vertexWarpingVeryStrong);
        vertexWarpingDropdownListText[5].Localize(LanguageManager.CurrentLanguage.options.graphics_vertexWarpingAbsurd);

        graphicsContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.graphics_customColorPalette, path: ["Custom Color Palette", "Text"]);

        graphicsContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.graphics_customPaletteTexture, path: ["Color Palette Texture", "Text"]);

        graphicsContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.graphics_customColorPaletteSelect, path: ["Color Palette Texture", "Action Button(Clone)", "Text"]);

        graphicsContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.graphics_colorCompression, path: ["Color Compression", "Text"]);

        GameObject colorCompression = FindDescendant(graphicsContent, "Color Compression", "Dropdown(Clone)");
        TMP_Dropdown colorCompressionDropdown = colorCompression.GetComponent<TMP_Dropdown>();
        List<TMP_Dropdown.OptionData> colorCompressionDropdownListText = colorCompressionDropdown.options;

        colorCompressionDropdownListText[0].Localize(LanguageManager.CurrentLanguage.options.graphics_colorCompressionNone);
        colorCompressionDropdownListText[1].Localize(LanguageManager.CurrentLanguage.options.graphics_colorCompressionLight);
        colorCompressionDropdownListText[2].Localize(LanguageManager.CurrentLanguage.options.graphics_colorCompressionMedium);
        colorCompressionDropdownListText[3].Localize(LanguageManager.CurrentLanguage.options.graphics_colorCompressionStrong);
        colorCompressionDropdownListText[4].Localize(LanguageManager.CurrentLanguage.options.graphics_colorCompressionVeryStrong);
        colorCompressionDropdownListText[5].Localize(LanguageManager.CurrentLanguage.options.graphics_colorCompressionAbsurd);
        
        //-- PERFORMANCE --
        graphicsContent.Localize<TextMeshProUGUI>("-- {0} --".FormatWith(LanguageManager.CurrentLanguage.options.graphics_performance), path: ["-- Performance --", "Text"]);

        graphicsContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.graphics_performanceSimpleExplosions, path: ["Simpler Explosions", "Text"]);

        graphicsContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.graphics_performanceSimpleFire, path: ["Simpler Fire", "Text"]);

        graphicsContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.graphics_performanceSimpleSpawn, path: ["Simpler Spawn Effects", "Text"]);

        graphicsContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.graphics_performanceDisableEnviParticles, path: ["Disable Environmental Particle Effects", "Text"]);

        graphicsContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.graphics_performanceDisableEnviHitParticles, path: ["Disable Environmental Hit Particles", "Text"]);

        graphicsContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.graphics_performanceDisableHeatWaves, path: ["Disable Heat Waves", "Text"]);

        //-- GORE --
        graphicsContent.Localize<TextMeshProUGUI>("-- {0} --".FormatWith(LanguageManager.CurrentLanguage.options.graphics_gore), path: ["-- Gore --", "Text"]);

        graphicsContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.graphics_goreEnable, path: ["Enable Blood & Gore", "Text"]);

        graphicsContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.graphics_goreDisablePhysics, path: ["Freeze Gore Physics", "Text"]);

        graphicsContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.graphics_goreMaxBloodStains, path: ["Max Bloodstains", "Text"]);

        graphicsContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.graphics_goreBloodChance, path: ["Bloodstain Chance", "Text"]);

        graphicsContent.Localize<TextMeshProUGUI>(LanguageManager.CurrentLanguage.options.graphics_goreMaxGore, path: ["Max Gore Per Room", "Text"]);
    }
}
