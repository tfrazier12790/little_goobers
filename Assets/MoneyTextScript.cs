using TMPro;
using UnityEngine;

public class MoneyTextScript : MonoBehaviour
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
        text.text = $"Coin: {monsterScript.coins}";
    }
}
