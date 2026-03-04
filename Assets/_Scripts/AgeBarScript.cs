using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class AgeBarScript : MonoBehaviour
{
    public List<Sprite> sprites;
    SpriteRenderer sr;
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetPercentageSprite(float current, float end)
    {
        //if (current / end < 1)
        //{
        //    sr.sprite = sprites[Mathf.FloorToInt((current / end) * 57)];
        //} else { sr.sprite = sprites[57]; }

        if (current / end >= 1)
        {
            sr.sprite = sprites[57];
        } else if (current / end <=0)
        {
            sr.sprite = sprites[0];
        } else
        {
            sr.sprite = sprites[Mathf.FloorToInt((current / end) * 57)];
        }
    }
}
