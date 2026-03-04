using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum colorPalette { GREEN, RED, BLUE, PURPLE }

public class PaletteManagerScript : MonoBehaviour
{
    public static PaletteManagerScript Instance;
    public Material paletteMaterial;
    public Image[] mainBackground;
    public Image[] selectedBackgrounds;
    public Image[] pettingMGTargetColors;
    public Camera mainCam;
    public colorPalette currentPalette = colorPalette.GREEN;

    [Header("Source Colors (Original Palette")]
    public Color[] sourceColors = new Color[5];

    [Header("TargetColors")]
    public Color[] targetPalette = new Color[5];

    [Header("TextMeshPro Targets")]
    public List<TMP_Text> themedTexts = new List<TMP_Text>();
    public List<TMP_Text> themedTextsInverted = new List<TMP_Text>();
    public int targetTextColorIndex = 4;

    [Header("Color Palettes")]
    public Color[] defaultTheme;
    public Color[] redTheme;
    public Color[] blueTheme;
    public Color[] purpleTheme;


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        mainCam = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();

        int savedPaletteIndex = PlayerPrefs.GetInt("SelectedPalette", 0);
        colorPalette loadedPalette = (colorPalette)savedPaletteIndex;

        switch (loadedPalette)
        {
            case colorPalette.GREEN: SetDefaultPalette(); break;
            case colorPalette.BLUE: SetBluePalette(); break;
            case colorPalette.RED: SetRedPalette(); break;
            case colorPalette.PURPLE: SetPurplePalette(); break;
            default: break;
        }
        //ApplyTheme();
    }

    public void ApplyTheme()
    {
        paletteMaterial.SetColor("_SourceColor0", sourceColors[0]);
        paletteMaterial.SetColor("_SourceColor1", sourceColors[1]);
        paletteMaterial.SetColor("_SourceColor2", sourceColors[2]);
        paletteMaterial.SetColor("_SourceColor3", sourceColors[3]);
        paletteMaterial.SetColor("_SourceColor4", sourceColors[4]);

        paletteMaterial.SetColor("_TargetColor0", targetPalette[0]);
        paletteMaterial.SetColor("_TargetColor1", targetPalette[1]);
        paletteMaterial.SetColor("_TargetColor2", targetPalette[2]);
        paletteMaterial.SetColor("_TargetColor3", targetPalette[3]);
        paletteMaterial.SetColor("_TargetColor4", targetPalette[4]);

        foreach (TMP_Text text in themedTexts)
        {
            if(text!= null && targetTextColorIndex < targetPalette.Length)
            {
                text.color = targetPalette[targetTextColorIndex];
            }
        }
        foreach (TMP_Text text in themedTextsInverted)
        {
            if(text != null)
            {
                text.color = targetPalette[0];
            }
        }
        foreach(Image image in mainBackground)
        {
            image.color = targetPalette[0];
        }
        foreach (Image image in selectedBackgrounds)
        {
            image.color = targetPalette[4];
        }
        foreach (Image image in pettingMGTargetColors)
        {
            image.color = targetPalette[3];
        }
        mainCam.backgroundColor = targetPalette[0];
    }
    public void SetDefaultPalette()
    {
        for (int i = 0; i < 5; i++)
        {
            targetPalette[i] = defaultTheme[i];
        }
        currentPalette = colorPalette.GREEN;
        PlayerPrefs.SetInt("SelectedPalette", (int)currentPalette);
        PlayerPrefs.Save();
        ApplyTheme();
    }
    public void SetRedPalette()
    {
        for (int i = 0; i < 5; i++)
        {
            targetPalette[i] = redTheme[i];
        }
        currentPalette = colorPalette.RED;
        PlayerPrefs.SetInt("SelectedPalette", (int)currentPalette);
        PlayerPrefs.Save();
        ApplyTheme();
    }
    public void SetBluePalette()
    {
        for (int i = 0; i < 5; i++)
        {
            targetPalette[i] = blueTheme[i];
        }
        currentPalette = colorPalette.BLUE;
        PlayerPrefs.SetInt("SelectedPalette", (int)currentPalette);
        PlayerPrefs.Save();
        ApplyTheme();
    }
    public void SetPurplePalette()
    {
        for (int i = 0; i < 5; i++)
        {
            targetPalette[i] = purpleTheme[i];
        }
        currentPalette = colorPalette.PURPLE;
        PlayerPrefs.SetInt("SelectedPalette", (int)currentPalette);
        PlayerPrefs.Save();
        ApplyTheme();
    }
}
