using System.Collections.Generic;
using UnityEngine;

public class HealthBarScript : MonoBehaviour
{
    public List<Sprite> sprites;
    [SerializeField] SpriteRenderer sr;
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
        if (sr != null)
        {

            if (current / end <= 0)
            {
                sr.sprite = sprites[0];
            } else if (current / end  >= 1)
            {
                sr.sprite = sprites[57];
            } else
            {
                sr.sprite = sprites[Mathf.FloorToInt((current / end) * 57)];
            }
        } else
        {
            sr = GetComponent<SpriteRenderer>();
            Debug.Log($"Current: {current} End: {end}");
            if (current / end <= 0)
            {
                sr.sprite = sprites[0];
            }
            else if (current / end >= 1)
            {
                sr.sprite = sprites[57];
            }
            else
            {
                sr.sprite = sprites[Mathf.FloorToInt((current / end) * 57)];
            }
        }
    }
}
