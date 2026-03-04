using TMPro;
using UnityEngine;

public class AgeTextScript : MonoBehaviour
{

    MonsterScript monster;
    TMP_Text text;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        monster = FindFirstObjectByType<MonsterScript>();
        text = GetComponent<TMP_Text>();
    }

    // Update is called once per frame
    void Update()
    {
        if (monster != null)
        {
            text.text = "Age:" + monster.age.ToString("00");
        }
        else
        {
            monster = FindFirstObjectByType<MonsterScript>();
        }
    }
}
