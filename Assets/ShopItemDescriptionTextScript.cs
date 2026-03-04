using TMPro;
using UnityEngine;

public class ShopItemDescriptionTextScript : MonoBehaviour
{
    public TMP_Text text;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        text = GetComponent<TMP_Text>();
    }

    // Update is called once per frame
    void Update()
    {
        switch (MenuSystemScript.Instance.currentShopMenuSelection)
        {
            case 0:
                text.text = $"Food"; break;
            case 1:
                text.text = $"Cleaning Supplies"; break;
            case 2:
                text.text = $"Close Shop"; break;
            default:
                break;
        }
    }
}
