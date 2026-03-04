using System.Collections.Generic;
using UnityEngine;

public class CaveEnemyBaseScript : MonoBehaviour
{
    public List<EnemySO> enemiesData;
    public EnemySO enemyData;
    private SpriteRenderer sr;
    [SerializeField] private GameObject healthBar;
    private HealthBarScript healthBarScript;
    [SerializeField] List<GameObject> moveOptionsObjects;

    public int maxHealth;
    public int currentHealth;
    public int damage;
    public float timer = 1;

    void Start()
    {
        enemyData = enemiesData[Random.Range(0, enemiesData.Count)];
        sr = GetComponent<SpriteRenderer>();
        sr.sprite = enemyData.sprites[0];
        maxHealth = enemyData.pluck * 2;
        currentHealth = maxHealth;
        damage = enemyData.guts;
        healthBarScript = healthBar.GetComponent<HealthBarScript>();
    }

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

    public void RemoveOneOption(int choiceToRemove)
    {
        moveOptionsObjects[choiceToRemove].SetActive(false);
    }
}
