using System.Collections.Generic;
using UnityEngine;

public class ColorCheckerScript : MonoBehaviour
{
    [Tooltip("Enable to log all unique colors found in sprites in the scene.")]
    public bool logColors = true;
    public SpriteRenderer[] spriteRenderers;

    void Start()
    {
        HashSet<Color> uniqueColors = new HashSet<Color>();

        // Find all SpriteRenderers in the scene
        spriteRenderers = FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None);

        foreach (SpriteRenderer sr in spriteRenderers)
        {
            if (sr.sprite == null) continue;

            Texture2D tex = sr.sprite.texture;

            // If it's not readable, we skip it
            try
            {
                Color[] pixels = tex.GetPixels();
                foreach (Color pixel in pixels)
                {
                    // Skip fully transparent pixels
                    if (pixel.a > 0.01f)
                        uniqueColors.Add(pixel);
                }
            }
            catch
            {
                Debug.LogWarning($"Texture on {sr.gameObject.name} is not readable.");
            }
        }

        if (logColors)
        {
            Debug.Log($"Found {uniqueColors.Count} unique colors:");
            foreach (Color color in uniqueColors)
            {
                Debug.Log($"Color: {color} (RGB: {color.r:F3}, {color.g:F3}, {color.b:F3})");
            }
        }
    }
}
