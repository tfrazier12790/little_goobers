using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class FoodQuantityTextScript : MonoBehaviour
{
    public TMP_Text text;
    public GameObject monster;
    public MonsterScript monsterScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        monster = GameObject.FindGameObjectWithTag("Monster");
        monsterScript = monster.GetComponent<MonsterScript>();
        text = GetComponent<TMP_Text>();
    }

    // Update is called once per frame
    void Update()
    {
        switch (MenuSystemScript.Instance.currentShopMenuSelection)
        {
            case 0:
                text.text = $"QTY: {monsterScript.foodAmount}"; break;
            case 1:
                text.text = $"QTY: {monsterScript.cleaningSupplyAmount}"; break;
            case 2:
                text.text = $"QTY: --"; break;
            default:
                break;
        }
    }
}
