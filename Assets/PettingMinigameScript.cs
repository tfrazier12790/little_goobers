using UnityEngine;
using UnityEngine.UI;

public class PettingMinigameScript : MonoBehaviour
{
    public Slider slider;
    public float sliderSpeed = 2.5f;
    public bool right = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        slider = GetComponent<Slider>();
    }

    // Update is called once per frame
    void Update()
    {
        if (right)
        {
            slider.value += sliderSpeed * Time.deltaTime;
            if (slider.value == 1)
            {
                right = false;
            }
        } else if (!right)
        {
            slider.value -= sliderSpeed * Time.deltaTime;
            if (slider.value == -1)
            {
                right = true;
            }
        }
    }

    public float ReturnSliderValue()
    {
        return slider.value;
    }
}
