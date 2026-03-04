using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class MonsterManagerScript : MonoBehaviour
{
    public static MonsterManagerScript Instance;

    [SerializeField] public List<MonsterSO> monsterList;

    private Dictionary<string, MonsterSO> monsterIDs;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            BuildDictionary();

            Debug.Log(monsterIDs);
        } else
        {
            Destroy(gameObject);
        }
    }

    private void BuildDictionary()
    {
        monsterIDs = new Dictionary<string, MonsterSO>();
        foreach (MonsterSO monster in monsterList)
        {
            if(!string.IsNullOrEmpty(monster.monsterID))
            {
                monsterIDs[monster.monsterID] = monster;
            }
        }
    }

    public MonsterSO GetMonsterByID(string id)
    {
        if (monsterIDs.TryGetValue(id, out MonsterSO monster)) { return monster; }

        Debug.Log($"Monster ID: {id} Not Found.");
        return null;
    }
}
