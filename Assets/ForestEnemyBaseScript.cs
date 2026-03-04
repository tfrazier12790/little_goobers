using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class ForestEnemyBaseScript : MonoBehaviour
{
    public List<EnemySO> enemiesData;
    public EnemySO enemyData;
    private SpriteRenderer sr;
    [SerializeField] private GameObject healthBar;
    private HealthBarScript healthBarScript;
    [SerializeField] List<GameObject> moveOptionsObjects;
    //public List<float> moveProbabilities; //0 is Rocks Prob, 1 is Paper Prob, 2 is Scissors Prob

    public int maxHealth;
    public int currentHealth;
    public int damage;
    public float timer = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        
        //moveProbabilities.Add(enemyData.rocksChance);
        //moveProbabilities.Add(enemyData.paperChance);
        //moveProbabilities.Add(enemyData.scissorsChance);
    }

    // Update is called once per frame
    void Update()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
        }
        else if (sr.sprite == enemyData.sprites[0]) 
        { 
            sr.sprite = enemyData.sprites[1];
            timer = 1;
        }
        else if (sr.sprite == enemyData.sprites[1])
        {
            sr.sprite = enemyData.sprites[0];
            timer = 1;
        }
    }

    public void PrepareBattle()
    {
        ActivateHealthBar();
        healthBarScript.SetPercentageSprite(currentHealth, maxHealth);
        foreach (GameObject go in moveOptionsObjects)
        {
            go.SetActive(true);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        healthBarScript.SetPercentageSprite(currentHealth, maxHealth);
    }

    public void ActivateHealthBar()
    {
        healthBar.SetActive(true);
    }

    public void ShowAllMoves()
    {
        foreach (GameObject go in moveOptionsObjects)
        {
            go.SetActive(true);
        }
    }

    public void RemoveTwoChoices(int choiceToKeep)
    {
        for (int i = 0; i < moveOptionsObjects.Count; i++)
        {
            if (i != choiceToKeep)
            {
                moveOptionsObjects[i].SetActive(false);
            }
        }
    }

    public void RemoveOneOption (int choiceToRemove)
    {
        moveOptionsObjects[choiceToRemove].SetActive(false);
    }

    public void SetEnemyData(string locationType)
    {
        Debug.Log("Set Enemy Data Called");
        if (locationType == "Forest")
        {
            enemyData = enemiesData[Random.Range(0, 5)];
        } else if (locationType == "Cave")
        {
            enemyData = enemiesData[Random.Range(5, 10)];
        } else if (locationType == "Lair")
        {
            enemyData = enemiesData[Random.Range(10, enemiesData.Count)];
        }
        sr = GetComponent<SpriteRenderer>();
        healthBarScript = healthBar.GetComponent<HealthBarScript>();
        sr.sprite = enemyData.sprites[0];
        maxHealth = enemyData.pluck * 2;
        currentHealth = maxHealth;
        damage = enemyData.guts;
    }

    //public void RemoveRockChoice()
    //{
    //    moveOptionsObjects[0].SetActive(false);
    //}

    //public void RemovePaperChoice()
    //{
    //    moveOptionsObjects[1].SetActive(false);
    //}

    //public void RemoveScissorsChoice()
    //{
    //    moveOptionsObjects[2].SetActive(false);
    //}
}
