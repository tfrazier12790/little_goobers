using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[System.Serializable]
public class Monster
{
    public MonsterStage currentStage = MonsterStage.EGG;
    public List<Sprite> sprites;
    public List<Sprite> happySprites;
    public MonsterSO monsterSO;
}

public static class CoroutineUtil
{
    public static IEnumerator WaitForRealSeconds(float time)
    {
        float start = Time.realtimeSinceStartup;
        while (Time.realtimeSinceStartup < start + time)
        {
            yield return null;
        }
    }
}

[System.Serializable]
public class MonsterData
{
    public string monsterID;
    public string monsterName;
    public string monsterGivenName;
    public MonsterStage monsterStage;

    public float ageTimer;
    public int age;
    public int deathAgeDays;
    public float deathAgeSeconds;

    public float hunger;
    public float energy;
    public float cleanliness;
    public float lastExplore;

    public bool hasHungerHitZero;
    public bool hasCleanlinessHitZero;
    public bool hasExploreTimerHitZero;

    public float happiness;

    public string lastSavedTime;

    public int guts;
    public int smarts;
    public int pluck;
    public int level;
    public int currentExp;
    public int expToLevel;

    public int coins;
    public int foodQuantity;
    public int cleaningSupplyQuantity;

    public int monstersRaisedNumber;
    public int maxHP;
    public DateTime GetLastSavedDateTime() => DateTime.Parse(lastSavedTime);
    public void SetLastSavedTime() => lastSavedTime = DateTime.UtcNow.ToString("o");
}

public enum MonsterStage { EGG, BABY, ADULT }

public class MonsterScript : MonoBehaviour
{
    public List<MonsterSO> monsterList;
    public List<Sprite> eggSpriteList;
    bool happyAnimationPlaying = false;

    public Monster monster;
    public string givenName;
    public float animationTimer = 0;
    public SpriteRenderer sr;
    public AgeBarScript ageBar;
    public HappinessBarScript happinessBar;
    public HungerBarScript hungerBar;
    public EnergyBarScript energyBar;
    public HealthBarScript healthBar;
    public int monstersRaised = 0;
    public bool resetGame = false;

    public int coins = 3;
    public int foodAmount = 0;
    public int cleaningSupplyAmount = 0;

    public int currentExperience = 0;
    public int experienceToLevel = 10;
    public int level = 1;
    public bool dead = false;

    public int maxHealth = 5;
    public int currentHealth = 5;
    public int currentGuts;
    public int currentSmarts;
    public int currentPluck;

    public float maxHunger = 86400;
    public float currentHunger;
    public bool hasHungerHitZero = false;

    public float maxEnergy = 86400;
    public float currentEnergy;

    public int age = 0;
    public float ageTimer;
    public float timeToAgeUp = 60;
    public int deathAgeDays = 15;
    public float deathAgeSeconds;
    public GameObject ageText;

    public float cleanliness;
    public float maxCleanliness = 86400;
    public bool hasCleanlinessHitZero = false;

    public float timeSinceLastExplore;
    public float exploreTimer = 86400;
    public bool hasExploreTimerHitZero = false;

    public float happiness;
    public bool hasHappinessHitZero = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MonsterData data = SaveManager.Load();
        if (data != null )
        {
            ApplySaveDate(data);
        } else
        {
            Debug.Log("No save data found, initializing new monster...");
            InitializeDefaultMonster();
            SaveManager.Save(GetSaveData());
        }

        maxHealth = currentPluck * 2;
        sr = GetComponent<SpriteRenderer>();
        ageBar = FindFirstObjectByType<AgeBarScript>();
        happinessBar = FindFirstObjectByType<HappinessBarScript>();
        energyBar = FindFirstObjectByType<EnergyBarScript>();
        hungerBar = FindFirstObjectByType<HungerBarScript>();
        healthBar = transform.GetChild(0).GetComponent<HealthBarScript>();

        GameControllerScript.Instance.SpawnDirt();
    }

    public void InitializeDefaultMonster()
    {
        givenName = "";
        if (monstersRaised == 0 || resetGame == true)
        {
            coins = 10;
            foodAmount = 3;
            cleaningSupplyAmount = 1;
        }
        GameControllerScript.Instance.HideUIExceptAge();
        monster.currentStage = MonsterStage.EGG;
        monster.sprites = new List<Sprite>();
        foreach (Sprite sprite in eggSpriteList)
        {
            monster.sprites.Add(sprite);
        }
        MenuSystemScript.Instance.currentState = MenuState.NOINPUT;
        currentExperience = 0;
        level = 0;
        currentHunger = 57600;
        currentEnergy = 86400;
        ageTimer = 0;
        age = 0;
        deathAgeSeconds = UnityEngine.Random.Range(0f, 86400f);
        deathAgeDays = 15;
        hasCleanlinessHitZero = false;
        hasHungerHitZero = false;
        hasExploreTimerHitZero = false;
        cleanliness = 84600;
        timeSinceLastExplore = 86400;
        sr.sprite = monster.sprites[0];
        resetGame = false;
        dead = false;
        //SaveManager.Save(GetSaveData());
    }

    // Update is called once per frame
    void Update()
    {
        //FOR DEBUGGING! UNDO LATER!
        if (Input.GetKeyDown(KeyCode.F))
        {
            //ageTimer = 0;
            //currentHunger = 84600;
            //currentEnergy = 3;
            //cleanliness = 84600;
            //timeSinceLastExplore = 84600;
            InitializeDefaultMonster();

        }

        if (age >= deathAgeDays && ageTimer >= deathAgeSeconds && dead == false)
        {
            dead = true;
            StartCoroutine(MonsterDeath());
        }

        if (currentHunger < 0)
        {
            currentHunger = 0;
            hasHungerHitZero = true;
        }

        if (currentEnergy < 0)
        {
            currentEnergy = 0;
        }

        if (cleanliness < 0)
        {
            cleanliness = 0;
            if (hasCleanlinessHitZero == false)
            {
                hasCleanlinessHitZero = true;
                deathAgeDays--;
            }
        }

        if (timeSinceLastExplore < 0)
        {
            timeSinceLastExplore = 0;
            if (hasExploreTimerHitZero == false)
            {
                hasExploreTimerHitZero = true;
                deathAgeSeconds--;
            }
        }

        if (monster.currentStage == MonsterStage.EGG)
        {
            //change for release
            timeToAgeUp = 5;
            //sr.sprite = monster.sprites[0];
            
            ageTimer += Time.deltaTime;
            ageBar.SetPercentageSprite(ageTimer, timeToAgeUp);
            ageText.GetComponent<TMP_Text>().text = "AGE: 00";
            //currentHunger = 0;
            //currentEnergy = 0;
            //happiness = 6f;
            if (ageTimer >= timeToAgeUp)
            {
                ageTimer = 0;
                Time.timeScale = 0;
                StartCoroutine(HatchEgg());
            }
        }

        if (monster.currentStage == MonsterStage.BABY)
        {
            if (!happyAnimationPlaying)
            {
                if (animationTimer < 1)
                {
                    animationTimer += Time.deltaTime;
                }
                else
                {
                    IdleSpriteController();
                    animationTimer = 0;
                }
            }

            currentHunger -= Time.deltaTime;


            timeToAgeUp = 86400;
            if (ageTimer >= timeToAgeUp)
            {
                ageTimer -= timeToAgeUp;
                age++;
            }
            ageTimer += Time.deltaTime;
            currentEnergy += Time.deltaTime;
            ageText.GetComponent<TMP_Text>().text = $"Age: {age.ToString("00")}";
            if (currentEnergy > 86400)
            {
                currentEnergy = 86400;
            }
            cleanliness -= Time.deltaTime;
            timeSinceLastExplore -= Time.deltaTime;

            happiness = ((currentHunger / maxHunger) * 3) + (timeSinceLastExplore / exploreTimer) + ((cleanliness / maxCleanliness) * 2);
            if (happiness < 0)
            {
                happiness = 0;
                if (hasHappinessHitZero == false)
                {
                    hasHappinessHitZero = true;
                    deathAgeDays--;
                }
            }

            if (GameControllerScript.Instance.currentState == GameState.MAIN)
            {
                happinessBar.SetPercentageSprite(happiness, 6);
                hungerBar.SetPercentageSprite(currentHunger, maxHunger);
                ageBar.SetPercentageSprite(ageTimer, timeToAgeUp);
                energyBar.SetPercentageSprite(currentEnergy, maxEnergy);
            }

            if (currentExperience >= experienceToLevel) { LevelUp(); }
        }
    }

    IEnumerator HatchEgg()
    {
        for (int i = 0; i < monster.sprites.Count; i++)
        {
            sr.sprite = monster.sprites[i];
            yield return StartCoroutine(CoroutineUtil.WaitForRealSeconds(2f));
        }
        
        monster.monsterSO = monsterList[UnityEngine.Random.Range(0, monsterList.Count)];
        monster.sprites = new List<Sprite>();
        monster.happySprites = new List<Sprite>();
        foreach (Sprite sprite in monster.monsterSO.sprites)
        {
            monster.sprites.Add(sprite);
        }
        foreach (Sprite sprite in monster.monsterSO.happySprites)
        {
            monster.happySprites.Add(sprite);
        }
        //currentHunger = maxHunger * 0.75f;
        currentEnergy = 86400;
        currentGuts = monster.monsterSO.startingGuts;
        currentSmarts = monster.monsterSO.startingSmarts;
        currentPluck = monster.monsterSO.startingPluck;
        level = 1;
        currentExperience = 0;
        experienceToLevel = 10;
        age = 1;
        sr.sprite = monster.sprites[0];
        yield return StartCoroutine(GameControllerScript.Instance.DisplayRPSText($"You have hatched a {monster.monsterSO.monsterName}!"));
        yield return StartCoroutine(MenuSystemScript.Instance.NameMonster());
        MenuSystemScript.Instance.currentState = MenuState.NONE;
        monster.currentStage = MonsterStage.BABY;
        GameControllerScript.Instance.ShowUI();
        monstersRaised++;
        Time.timeScale = 1f;
    }



    private void IdleSpriteController()
    {
        if (sr.sprite == monster.sprites[0]) { sr.sprite = monster.sprites[1]; }
        else if (sr.sprite == monster.sprites[1]) { sr.sprite = monster.sprites[0]; }
    }

    public void LevelUp()
    {
        currentExperience -= experienceToLevel;
        level++;

        if (monster.monsterSO.primaryStat == "Guts")
        {
            currentGuts++;
        } else if (monster.monsterSO.primaryStat == "Smarts")
        {
            currentSmarts++;
        } else if (monster.monsterSO.primaryStat == "Pluck")
        {
            currentPluck++;
        }

        if (level % 2 == 0)
        {
            if (monster.monsterSO.secondaryStat == "Guts")
            {
                currentGuts++;
            } else if (monster.monsterSO.secondaryStat == "Smarts") {
                currentSmarts++;
            } else if (monster.monsterSO.secondaryStat == "Pluck")
            {
                currentPluck++;
            }
        }

        if (level % 3 == 0)
        {
            if (monster.monsterSO.primaryStat != "Guts" && monster.monsterSO.secondaryStat != "Guts") {
                currentGuts++;
            } else if (monster.monsterSO.primaryStat != "Smarts" && monster.monsterSO.secondaryStat != "Smarts") {
                currentSmarts++;
            } else if(monster.monsterSO.primaryStat != "Pluck" && monster.monsterSO.secondaryStat != "Pluck") {
                currentPluck++;
            }
        }
        experienceToLevel += 10 + Mathf.RoundToInt(Mathf.Pow(level, .3f));
        
    }

    public void AddExperience(int expGain)
    {
        currentExperience += expGain;
    } 

    public void ActivateHealthBar(bool activateBool)
    {
        healthBar.gameObject.SetActive(activateBool);
        healthBar.SetPercentageSprite(currentHealth, maxHealth);
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        healthBar.SetPercentageSprite(currentHealth, maxHealth);
    }

    public void AddCoins(int coinAmount)
    {
        coins += coinAmount;
    }

    public void ResetTimeSinceLastExplore()
    {
        timeSinceLastExplore = exploreTimer;
        if (timeSinceLastExplore > exploreTimer)
        {
            timeSinceLastExplore = exploreTimer = 0;
        }
    }

    public void AddToHunger(int foodAmount)
    {
        currentHunger += foodAmount * 2880;
        if (currentHunger > maxHunger)
        {
            currentHunger = maxHunger;
        }
    }

    public void AddToCleanliness(int dirtAmount)
    {
        cleanliness += 8640 * dirtAmount;
        if (cleanliness > maxCleanliness)
        {
            cleanliness = maxCleanliness;
        }
    }

    public MonsterData GetSaveData()
    {
        return new MonsterData
        {
            monsterID = monster.monsterSO.monsterID,
            monsterGivenName = givenName,
            monsterStage = monster.currentStage,
            ageTimer = ageTimer,
            age = age,
            hunger = currentHunger,
            energy = currentEnergy,
            cleanliness = cleanliness,
            lastExplore = timeSinceLastExplore,
            happiness = happiness,
            lastSavedTime = DateTime.UtcNow.ToString("o"),
            guts = currentGuts,
            smarts = currentSmarts,
            pluck = currentPluck,
            level = level,
            currentExp = currentExperience,
            expToLevel = experienceToLevel,
            coins = coins,
            foodQuantity = foodAmount,
            cleaningSupplyQuantity = cleaningSupplyAmount,
            monstersRaisedNumber = monstersRaised,
            maxHP = maxHealth,
            deathAgeDays = deathAgeDays,
            deathAgeSeconds = deathAgeSeconds,
            hasHungerHitZero = hasHungerHitZero,
            hasCleanlinessHitZero = hasCleanlinessHitZero,
            hasExploreTimerHitZero = hasExploreTimerHitZero,
        };
    }

    public void ApplySaveDate(MonsterData data)
    {
        monster.monsterSO = MonsterManagerScript.Instance.GetMonsterByID(data.monsterID);
        givenName = data.monsterGivenName;
        sr.sprite = monster.monsterSO.sprites[0];
        ageTimer = data.ageTimer;
        age = data.age;
        currentHunger = data.hunger;
        currentEnergy = data.energy;
        cleanliness = data.cleanliness;
        timeSinceLastExplore = data.lastExplore;
        happiness = data.happiness;
        currentGuts = data.guts;
        currentSmarts = data.smarts;
        currentPluck = data.pluck;
        level = data.level;
        currentExperience = data.currentExp;
        experienceToLevel = data.expToLevel;
        coins = data.coins;
        cleaningSupplyAmount = data.cleaningSupplyQuantity;
        foodAmount = data.foodQuantity;
        monstersRaised = data.monstersRaisedNumber;
        maxHealth = data.maxHP;
        deathAgeDays = data.deathAgeDays;
        deathAgeSeconds = data.deathAgeSeconds;
        hasHungerHitZero = data.hasHungerHitZero;
        hasCleanlinessHitZero = data.hasCleanlinessHitZero;
        hasExploreTimerHitZero = data.hasExploreTimerHitZero;

        foreach (Sprite sprite in monster.monsterSO.sprites)
        {
            monster.sprites.Add(sprite);
        }
        foreach (Sprite sprite in monster.monsterSO.happySprites)
        {
            monster.happySprites.Add(sprite);
        }

        Debug.Log(DateTime.Parse(data.lastSavedTime));
        DateTime lastSaved = DateTime.Parse(data.lastSavedTime);
        TimeSpan timePassed = DateTimeOffset.UtcNow - lastSaved;
        SimulateTimeAway((float)timePassed.TotalSeconds);
    }

    private void SimulateTimeAway(float totalSeconds)
    {
        Debug.Log($"Time since last save: {totalSeconds} seconds.");
        ageTimer += totalSeconds;
        currentHunger -= totalSeconds;
        cleanliness -= totalSeconds;
        timeSinceLastExplore -= totalSeconds;
        currentEnergy += totalSeconds;

        if (currentHunger < 0) currentHunger = 0;
        if (currentEnergy < 0)currentEnergy = 0;
        if (cleanliness < 0) cleanliness = 0;
        if (timeSinceLastExplore < 0) timeSinceLastExplore = 0;
        if (currentEnergy > 86400) currentEnergy = 86400;
    }

    private void OnApplicationQuit()
    {
        if (monster.currentStage != MonsterStage.EGG)
        {
            SaveManager.Save(GetSaveData());
        }
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause && monster.currentStage != MonsterStage.EGG)
        {
            SaveManager.Save(GetSaveData());
        }
    }

    public void SaveOnReset()
    {
        if (monster.currentStage != MonsterStage.EGG)
        {
            SaveManager.Save(GetSaveData());
        }
    }

    public int GetDirtAmount()
    {
        int amount = Mathf.FloorToInt(maxCleanliness - cleanliness) / 8640;
        return amount;
    }

    public IEnumerator PlayHappyAnimation()
    {
        GameState currentState = GameControllerScript.Instance.currentState;
        GameControllerScript.Instance.currentState = GameState.NOINPUT;
        happyAnimationPlaying = true;
        sr.sprite = monster.happySprites[0];
        yield return new WaitForSeconds(0.5f);
        sr.sprite = monster.happySprites[1];
        yield return new WaitForSeconds(0.5f);
        sr.sprite = monster.happySprites[0];
        yield return new WaitForSeconds(0.5f);
        sr.sprite = monster.happySprites[1];
        yield return new WaitForSeconds(0.5f);
        happyAnimationPlaying = false;
        sr.sprite = monster.sprites[0];
        GameControllerScript.Instance.currentState = currentState;
    }

    public void NameMonster(string name)
    {
        givenName = name;
    }

    public bool CheckEnergy()
    {
        if (currentEnergy > 28800)
        {
            currentEnergy -= 28800;
            return true;
        }
        else
        {
            StartCoroutine(GameControllerScript.Instance.DisplayRPSText($"{givenName} doesn't have enough energy!"));
            return false;
        }
    }

    public void HealHealth()
    {
        currentHealth = maxHealth;
    }

    public IEnumerator MonsterDeath()
    {
        GameControllerScript.Instance.currentState = GameState.MONSTERDEATH;
        yield return StartCoroutine(GameControllerScript.Instance.DisplayMonsterDeathText($"{givenName} has died of old age..."));
        yield return StartCoroutine(GameControllerScript.Instance.DisplayMonsterDeathText($"...but with each passing is a new beginning!"));
        InitializeDefaultMonster();
    }
}
