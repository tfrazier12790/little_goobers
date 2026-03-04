using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public enum GameState { MAIN, EXPLORE, FEED, PET, CLEAN, RPSWAITINGFORINPUT, NOINPUT, MONSTERDEATH }
public enum SnakeDirection { LEFT, RIGHT, UP, DOWN }
public enum FeedMGPosition { LEFT, MIDDLE, RIGHT }

public class GameControllerScript : MonoBehaviour
{
    public static GameControllerScript Instance;
    public GameState currentState;
    public GameObject monster;
    public GameObject treasureChest;
    public GameObject RPSText;
    public GameObject pettingMinigameSlider;
    public float pettingMinigameSliderValue;
    public bool pettingMGButtonHit = false;
    public bool leftButtonHit = false;
    public bool rightButtonHit = false;
    public int pettingMGHits = 3;
    public GameObject RPSResultsText;
    public Sprite treasureChestOpenSprite;
    public GameObject enemyBase;
    public List<GameObject> UIElements;

    bool choiceMade = false;
    public string RPSChoice = "";

    public Stack<GameObject> objectList = new Stack<GameObject>();

    public Vector3 mainPosition = new Vector3(0, .8f, 0);
    public Vector3 explorePosition = new Vector3(-2.5f, .8f, 0);

    public Vector3 exploreItemStartPosition = new Vector3(7.5f, .8f, 0);
    public int exploreItemIncrement = 5;
    public string exploreType = "";

    public HashSet<Vector3> snakeMGGridLocation = new HashSet<Vector3>();
    public List<Vector3> snakeMGDirtSpawnedLocations = new List<Vector3>();
    public List<Vector3> snakePartLocations = new List<Vector3>();
    public GameObject dirtPiece;
    public GameObject snakePiece;
    public GameObject snakeMGGrid;
    public List<GameObject> dirtPieces = new List<GameObject>();
    public GameObject dirtParent;
    public int snakeLength = 3;
    public List<GameObject> snakeParts = new List<GameObject>();
    public SnakeDirection snakeMoveDirection = SnakeDirection.DOWN;
    public Vector3 snakeStartingSpot = new Vector3(0, 3, 0);
    public bool snakeForwardInputCheck = false;
    public bool snakeCanTurn = true;

    public Vector3 feedPosition = new Vector3(0, -0.7f, 0);
    public Vector3 feedLeftPosition = new Vector3(-2.5f, -0.7f, 0);
    public Vector3 feedRightPosition = new Vector3(2.5f, -0.7f, 0);
    public FeedMGPosition monsterFeedPosition;
    public List<Vector3> foodStartingPositions = new List<Vector3> { new Vector3(0, 6, 0), new Vector3(-2.5f, 6, 0), new Vector3(2.5f, 6, 0) };
    public GameObject foodObject;
    public List<GameObject> foodObjectsList = new List<GameObject>();
    public int foodCaught = 0;
    public bool foodMGCanMove = true;

    public bool monsterDeathTextPrompt;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentState = GameState.MAIN;
        monster = GameObject.FindGameObjectWithTag("Monster");
        for (float y = -1.75f; y <= 3.75; y += .25f)
        {
            for (float x = -4f; x <= 4; x += .25f)
            {
                if ((-1.5f <= x && x <= 1.5f) && (-1.75f <= y && y <= -0.75f))
                {
                    snakeMGGridLocation.Add(new Vector3(x, y, 0));
                }
                else if ((-1.5f <= x && x <= 1.5f) && (2.5f <= y && y <= 3.75))
                {
                    snakeMGGridLocation.Add(new Vector3(x, y, 0));
                }
                else if ((-4 <= x && x <= -1.75) && (-0.75 <= y && y <= 2.5f))
                {
                    snakeMGGridLocation.Add(new Vector3(x, y, 0));
                }
                else if ((1.75 <= x && x <= 4) && (-0.75 <= y && y <= 2.5f))
                {
                    snakeMGGridLocation.Add(new Vector3(x, y, 0));
                }
            }
        }
    }

    public void SpawnDirt()
    {
        int dirtAmountToSpawn = monster.GetComponent<MonsterScript>().GetDirtAmount();
        for (int i = 0; i < dirtAmountToSpawn; i++)
        {
            AddDirt();
        }
    }

    public void StartExploreMode(int mode)
    {
        currentState = GameState.EXPLORE;
        MenuSystemScript.Instance.HideCurrentMenu();
        HideUI();
        monster.transform.position = explorePosition;
        //monster.GetComponent<MonsterScript>().currentEnergy -= 28800;
        if (dirtParent != null)
        {
            dirtParent.SetActive(false);
        }
        switch (mode)
        {
            case 0:
                PrepareForestMode();
                break;
            case 1:
                PrepareCaveMode();
                break;
            case 2:
                PrepareLairMode();
                break;
            default:
                break;
        }

        StartCoroutine(ExploreMove());

    }

    public void HideUI()
    {
        foreach (GameObject UIelement in UIElements)
        {
            UIelement.SetActive(false);
        }
        Debug.Log("Hide UI Called");
    }

    public void HideUIExceptAge()
    {
        Debug.Log("Hide UI Except Age Called");
        Debug.Log($"{UIElements.Count}");
        foreach (GameObject UIElement in UIElements)
        {
            Debug.Log($"{UIElement}");
            if (UIElement != UIElements[2] && UIElement != UIElements[5])
            {
                Debug.Log($"Hiding {UIElement.name}");
                UIElement.SetActive(false);
            } else
            {
                UIElement.SetActive(true);
            }
        }
    }

    public void ReturnToMainGame()
    {
        currentState = GameState.MAIN;
        ShowUI();
        monster.transform.position = mainPosition;
        MenuSystemScript.Instance.ShowCurrentMenu();
        if (dirtParent != null)
        {
            dirtParent.SetActive(true);
        }
    }

    public void ShowUI()
    {
        foreach (GameObject UIelement in UIElements)
        {
            UIelement.SetActive(true);
        }
    }

    private void PrepareForestMode()
    {
        //GameObject treasure = Instantiate(treasureChest);
        objectList.Push(Instantiate(treasureChest));
        GameObject firstEnemy = Instantiate(enemyBase);
        firstEnemy.GetComponent<ForestEnemyBaseScript>().SetEnemyData("Forest");
        objectList.Push(firstEnemy);
        exploreType = "Forest";
    }

    private void PrepareCaveMode()
    {
        objectList.Push(Instantiate(treasureChest));

        GameObject secondEnemy = Instantiate(enemyBase);
        secondEnemy.GetComponent<ForestEnemyBaseScript>().SetEnemyData("Cave");
        objectList.Push(secondEnemy);

        GameObject firstEnemy = Instantiate(enemyBase);
        firstEnemy.GetComponent<ForestEnemyBaseScript>().SetEnemyData("Forest");
        objectList.Push(firstEnemy);

        exploreType = "Cave";
    }

    private void PrepareLairMode()
    {
        objectList.Push(Instantiate(treasureChest));

        GameObject thirdEnemy = Instantiate(enemyBase);
        thirdEnemy.GetComponent<ForestEnemyBaseScript>().SetEnemyData("Lair");
        objectList.Push(thirdEnemy);

        GameObject secondEnemy = Instantiate(enemyBase);
        secondEnemy.GetComponent<ForestEnemyBaseScript>().SetEnemyData("Cave");
        objectList.Push(secondEnemy);

        GameObject firstEnemy = Instantiate(enemyBase);
        firstEnemy.GetComponent<ForestEnemyBaseScript>().SetEnemyData("Cave");
        objectList.Push(firstEnemy);
        exploreType = "Lair";
    }

    public IEnumerator ExploreMove()
    {
        while (objectList.Count > 0)
        {
            foreach (var item in objectList)
            {
                item.transform.position = exploreItemStartPosition;
            }
            GameObject exploreObject = objectList.Pop();
            //exploreObject.transform.position = exploreItemStartPosition;
            do
            {
                yield return new WaitForSeconds(1f);
                exploreObject.transform.position += Vector3.left;
                exploreItemIncrement--;
            } while (exploreItemIncrement > 0);
            if (exploreObject.CompareTag("TreasureChest"))
            {
                int coinsToGain = 4;
                exploreObject.GetComponent<SpriteRenderer>().sprite = treasureChestOpenSprite;
                if (exploreType == "Forest")
                {
                    coinsToGain = 4;
                }
                else if (exploreType == "Cave")
                {
                    coinsToGain = 6;
                }
                else if (exploreType == "Lair")
                {
                    coinsToGain = 8;
                }
                monster.GetComponent<MonsterScript>().AddCoins(coinsToGain);
                yield return StartCoroutine(DisplayRPSText($"You get {coinsToGain} coins!"));
            }
            else if (exploreObject.CompareTag("Enemy"))
            {
                exploreObject.GetComponent<ForestEnemyBaseScript>().PrepareBattle();
                yield return StartCoroutine(RocksPaperScissorsGame(exploreObject));
            }
            yield return new WaitForSeconds(1f);
            exploreItemIncrement = 5;
            Destroy(exploreObject);
        }
        monster.GetComponent<MonsterScript>().ResetTimeSinceLastExplore();
        yield return StartCoroutine(monster.GetComponent<MonsterScript>().PlayHappyAnimation());
        ReturnToMainGame();
    }

    private IEnumerator RocksPaperScissorsGame(GameObject exploreObject)
    {
        ForestEnemyBaseScript enemyScript = exploreObject.GetComponent<ForestEnemyBaseScript>();
        int monsterSmarts = monster.GetComponent<MonsterScript>().currentSmarts;
        int enemySmarts = enemyScript.enemyData.smarts;
        Dictionary<string, float> moveNamesAndChances = new Dictionary<string, float>();
        moveNamesAndChances["Rock"] = enemyScript.enemyData.rocksChance;
        moveNamesAndChances["Paper"] = enemyScript.enemyData.paperChance;
        moveNamesAndChances["Scissors"] = enemyScript.enemyData.scissorsChance;
        //List<string> moveNames = new List<string>();
        //moveNames.Add("Rock");
       // moveNames.Add("Paper");
        //moveNames.Add("Scissors");
        //List<string> possibleMoveChoices = new List<string>();
        //List<float> moveChance = new List<float>();
        //moveChance.Add(enemyScript.enemyData.rocksChance);
        //moveChance.Add(enemyScript.enemyData.paperChance);
        //moveChance.Add(enemyScript.enemyData.scissorsChance);
        string enemyMoveChoice = "";
        monster.GetComponent<MonsterScript>().ActivateHealthBar(true);
        int enemyHighestStat = enemyScript.enemyData.guts;
        int enemyMostLikelyMove = 0;
        int enemyRemovedChoice = 0;
        monster.GetComponent<MonsterScript>().HealHealth();

        if (enemyScript.enemyData.smarts > enemyHighestStat)
        {
            enemyMostLikelyMove = 1;
            enemyHighestStat = enemyScript.enemyData.smarts;
        }
        if (enemyScript.enemyData.pluck > enemyHighestStat)
        {
            enemyMostLikelyMove = 2;
            enemyHighestStat = enemyScript.enemyData.pluck;
        }

        Debug.Log($"Enemy highest stat: {moveNamesAndChances.ElementAt(enemyMostLikelyMove).Key}");
        if (monsterSmarts > enemySmarts)
        {
            yield return StartCoroutine(DisplayRPSText($"Your monster's smarts let it predict the enemies move!"));
        }

        do
        {
            enemyScript.ShowAllMoves();
            enemyMoveChoice = "";

            if (monsterSmarts > enemySmarts * 2)
            {
                enemyScript.RemoveTwoChoices(enemyMostLikelyMove);
                enemyMoveChoice = moveNamesAndChances.ElementAt(enemyMostLikelyMove).Key;
            }
            else if (monsterSmarts > enemySmarts)
            {
                List<int> ints = new List<int>();
                for (int i = 0; i < 3; i++)
                {
                    if (i != enemyMostLikelyMove)
                    {
                        ints.Add(i);
                    }
                }
                enemyRemovedChoice = ints[Random.Range(0, ints.Count)];
                enemyScript.RemoveOneOption(enemyRemovedChoice);
            }
            //wait for player to make choice
            while (!choiceMade)
            {
                RPSText.SetActive(true);
                currentState = GameState.RPSWAITINGFORINPUT;
                yield return null;
            }
            Debug.Log(RPSChoice);
            RPSText.SetActive(false);
            choiceMade = false;

            //enemy makes choice
            if (monsterSmarts <= enemySmarts && enemyMoveChoice == "")
            {
                float probability = enemyScript.enemyData.rocksChance + enemyScript.enemyData.paperChance + enemyScript.enemyData.scissorsChance;
                float randomChoice = UnityEngine.Random.Range(0f, probability);
                float choice = 0;

                for (int i = 0; i < 3; i++)
                {
                    choice += moveNamesAndChances.ElementAt(i).Value;
                    if (choice > randomChoice)
                    {
                        enemyMoveChoice = moveNamesAndChances.ElementAt(i).Key;
                        break;
                    }
                }
            }
            else if (monsterSmarts > enemySmarts && enemyMoveChoice == "") 
            {
                float probability = 0;
                float choice = 0;
                for (int i = 0; i < 3; i++)
                {
                    if (i != enemyRemovedChoice)
                    {
                        probability += moveNamesAndChances.ElementAt(i).Value;
                        Debug.Log($"Probablity: {probability}");
                    }
                }


                float randomChoice = Random.Range(0f, probability);
                for (int i = 0; i < 3; i++)
                {
                    if (i != enemyRemovedChoice)
                    {
                        choice += moveNamesAndChances.ElementAt(i).Value;
                        Debug.Log($"RandomChoice: {randomChoice} | Choice value: {choice}");
                        if (choice > randomChoice)
                        {
                            enemyMoveChoice = moveNamesAndChances.ElementAt(i).Key;
                            Debug.Log($"{enemyMoveChoice} chosen");
                            break;
                        }
                    }
                }
            }
            //} else if (monsterSmarts > enemySmarts * 2)
            //{
            //    enemyScript.RemoveTwoChoices(enemyMostLikelyMove);
            //}
            Debug.Log(enemyMoveChoice);

            //display results
            if (enemyMoveChoice == RPSChoice)
            {
                Debug.Log("Tie!");
                yield return StartCoroutine(DisplayRPSText($"You chose {RPSChoice}"));
                yield return StartCoroutine(DisplayRPSText($"Enemy chose {enemyMoveChoice}"));
                yield return StartCoroutine(DisplayRPSText("Tie!"));
            }
            else if ((enemyMoveChoice == "Rock" && RPSChoice == "Scissors") || (enemyMoveChoice == "Scissors" && RPSChoice == "Paper") || (enemyMoveChoice == "Paper" && RPSChoice == "Rock"))
            {
                Debug.Log("Player Lost!");
                yield return StartCoroutine(DisplayRPSText($"You chose {RPSChoice}"));
                yield return StartCoroutine(DisplayRPSText($"Enemy chose {enemyMoveChoice}"));
                monster.GetComponent<MonsterScript>().TakeDamage(enemyScript.enemyData.guts);

                yield return StartCoroutine(DisplayRPSText($"Player Takes {enemyScript.enemyData.guts} Damage!"));
            }
            else if ((enemyMoveChoice == "Rock" && RPSChoice == "Paper") || (enemyMoveChoice == "Paper" && RPSChoice == "Scissors") || (enemyMoveChoice == "Scissors" && RPSChoice == "Rock"))
            {
                Debug.Log("Player Wins!");
                yield return StartCoroutine(DisplayRPSText($"You chose {RPSChoice}"));
                yield return StartCoroutine(DisplayRPSText($"Enemy chose {enemyMoveChoice}"));
                enemyScript.TakeDamage(monster.GetComponent<MonsterScript>().currentGuts);

                yield return StartCoroutine(DisplayRPSText($"Enemy takes {monster.GetComponent<MonsterScript>().currentGuts} damage!"));
            }
        } while (exploreObject.GetComponent<ForestEnemyBaseScript>().currentHealth > 0 && monster.GetComponent<MonsterScript>().currentHealth > 0);

        monster.GetComponent<MonsterScript>().ActivateHealthBar(false);
        //if the player wins, destroy the enemy and continue the exploration
        if (monster.GetComponent<MonsterScript>().currentHealth <= 0)
        {
            yield return StartCoroutine(DisplayRPSText("You lose!"));
            foreach (GameObject obj in objectList)
            {
                GameObject.Destroy(obj);
            }
            GameObject.Destroy(exploreObject);
            objectList.Clear();
            ReturnToMainGame();
        }
        else if (enemyScript.currentHealth <= 0)
        {
            yield return StartCoroutine(DisplayRPSText("You win!"));
            monster.GetComponent<MonsterScript>().AddExperience(enemyScript.enemyData.experience);
        }
        //if the enemy wins, return player to the main game
    }

    public IEnumerator DisplayRPSText(string text)
    {
        currentState = GameState.NOINPUT;
        RPSResultsText.SetActive(true);
        RPSResultsText.GetComponentInChildren<TMP_Text>().text = text;
        yield return StartCoroutine(CoroutineUtil.WaitForRealSeconds(1.5f));
        RPSResultsText.SetActive(false);
        currentState = GameState.MAIN;
        //currentState = GameState.WAITINGFORINPUT;
    }

    public IEnumerator DisplayMonsterDeathText(string text)
    {
        Debug.Log("Display Monster Death Text Run");
        
        currentState = GameState.MONSTERDEATH;
        RPSResultsText.SetActive(true);
        RPSResultsText.GetComponentInChildren<TMP_Text>().text = text;
        yield return StartCoroutine(WaitForPlayerInput());
        monsterDeathTextPrompt = false;
        RPSResultsText.SetActive(false);
    }

    public void StartMainMode()
    {
        currentState = GameState.MAIN;
        monster.transform.position = mainPosition;
    }

    public void MakeChoice(string choiceName)
    {
        RPSChoice = choiceName;
        choiceMade = true;
    }

    public void StartPettingMode()
    {
        currentState = GameState.PET;
        MenuSystemScript.Instance.HideCurrentMenu();
        foreach (GameObject UIelement in UIElements)
        {
            UIelement.SetActive(false);
        }
        if (dirtParent != null)
        {
            dirtParent.SetActive(false);
        }
        StartCoroutine(StartPettingMinigame());
    }

    public IEnumerator StartPettingMinigame()
    {

        do
        {
            currentState = GameState.PET;
            pettingMinigameSlider.SetActive(true);
            yield return new WaitUntil(() => pettingMGButtonHit == true);
            pettingMGButtonHit = false;
            //get the value saved
            float currentSliderValue = pettingMinigameSliderValue;
            if (currentSliderValue < -0.8f && leftButtonHit)
            {
                pettingMGHits--;
            }
            else if (currentSliderValue > 0.8f && rightButtonHit)
            {
                pettingMGHits--;
            }
            leftButtonHit = false;
            rightButtonHit = false;
        } while (pettingMGHits > 0);
        pettingMinigameSlider.SetActive(false);
        yield return StartCoroutine(monster.GetComponent<MonsterScript>().PlayHappyAnimation());
        ReturnToMainGame();
    }

    public void PettingMinigameLeftButtonHit()
    {
        pettingMinigameSliderValue = pettingMinigameSlider.GetComponent<PettingMinigameScript>().ReturnSliderValue();
        leftButtonHit = true;
        pettingMGButtonHit = true;
    }
    public void PettingMinigameRightButtonHit()
    {
        pettingMinigameSliderValue = pettingMinigameSlider.GetComponent<PettingMinigameScript>().ReturnSliderValue();
        rightButtonHit = true;
        pettingMGButtonHit = true;
    }

    public void AddDirt()
    {
        if (dirtParent == null)
        {
            dirtParent = new GameObject("Dirt Pieces");
        }

        int randomInt;
        do
        {
            randomInt = Random.Range(0, snakeMGGridLocation.Count - 1);
        } while (snakeMGDirtSpawnedLocations.Contains(snakeMGGridLocation.ElementAt(randomInt)) || snakeMGGridLocation.ElementAt(randomInt) == new Vector3(0, 3, 0));

        GameObject dirtPieceToAdd = Instantiate(dirtPiece, snakeMGGridLocation.ElementAt(randomInt), Quaternion.identity);
        dirtPieces.Add(dirtPieceToAdd);
        dirtPieceToAdd.transform.SetParent(dirtParent.transform);

        snakeMGDirtSpawnedLocations.Add(snakeMGGridLocation.ElementAt(randomInt));
    }

    public void RemoveDirt(Vector3 location)
    {
        if (snakeMGDirtSpawnedLocations.Contains(location))
        {
            GameObject dirtToDestroy = dirtPieces[snakeMGDirtSpawnedLocations.IndexOf(location)];
            dirtPieces.Remove(dirtPieces[snakeMGDirtSpawnedLocations.IndexOf(location)]);
            GameObject.Destroy(dirtToDestroy);
            snakeMGDirtSpawnedLocations.Remove(location);
        }
    }

    public void ClearDirt()
    {
        foreach (GameObject dirt in dirtPieces)
        {
            GameObject.Destroy(dirt);
        }
        dirtPieces.Clear();
    }

    public void StartSnakeGame()
    {
        currentState = GameState.CLEAN;
        monster.GetComponent<MonsterScript>().cleaningSupplyAmount -= 1;
        MenuSystemScript.Instance.HideCurrentMenu();
        StartCoroutine(StartSnakeMinigame());
    }

    public IEnumerator StartSnakeMinigame()
    {
        int dirtCollected = 0;
        GameObject snakeMGGridObject = Instantiate(snakeMGGrid);
        bool continueSnakeGame = true;
        snakeLength = 3;
        GameObject snakeHead = Instantiate(snakePiece, snakeStartingSpot, Quaternion.identity);
        snakeParts.Add(Instantiate(snakePiece, snakeHead.transform.position, Quaternion.identity));
        snakePartLocations.Add(snakeHead.transform.position);
        do
        {
            snakeForwardInputCheck = false;
            snakeCanTurn = true;
            yield return StartCoroutine(WaitForSecondsOrInput(1));
            if (snakeMoveDirection == SnakeDirection.DOWN)
            {
                snakeHead.transform.position += new Vector3(0, -0.25f, 0);
                Debug.Log("Down!");
            }
            else if (snakeMoveDirection == SnakeDirection.UP)
            {
                snakeHead.transform.position += new Vector3(0, 0.25f, 0);
            }
            else if (snakeMoveDirection == SnakeDirection.LEFT)
            {
                snakeHead.transform.position += new Vector3(-0.25f, 0, 0);
            }
            else if (snakeMoveDirection == SnakeDirection.RIGHT)
            {
                snakeHead.transform.position += new Vector3(0.25f, 0, 0);
            }
            Debug.Log(snakeHead.transform.position.ToString());
            if (snakePartLocations.Contains(snakeHead.transform.position) || !snakeMGGridLocation.Contains(snakeHead.transform.position))
            {
                Debug.Log("Game Ended");
                continueSnakeGame = false;
            }
            else
            {
                snakePartLocations.Add(snakeHead.transform.position);
                snakeParts.Add(Instantiate(snakePiece, snakeHead.transform.position, Quaternion.identity));
                if (snakeMGDirtSpawnedLocations.Contains(snakeHead.transform.position))
                {
                    RemoveDirt(snakeHead.transform.position);
                    dirtCollected++;
                    snakeLength++;
                }
                if (snakePartLocations.Count > snakeLength)
                {
                    GameObject toDestroy = snakeParts[0];
                    snakeParts.RemoveAt(0);
                    GameObject.Destroy(toDestroy);
                    snakePartLocations.RemoveAt(0);
                }
                if (snakeMGDirtSpawnedLocations.Count <= 0)
                {
                    continueSnakeGame = false;
                }
            }
        } while (continueSnakeGame == true);
        GameObject.Destroy(snakeMGGridObject);
        foreach (var snakePart in snakeParts) { GameObject.Destroy(snakePart); }
        GameObject.Destroy(snakeHead);
        monster.GetComponent<MonsterScript>().AddToCleanliness(dirtCollected);
        yield return StartCoroutine(monster.GetComponent<MonsterScript>().PlayHappyAnimation());
        ReturnToMainGame();
    }

    public IEnumerator WaitForSecondsOrInput(float seconds)
    {
        float timer = 0f;
        while (timer < seconds && !SnakeForwardInputReceived())
        {
            timer += Time.unscaledDeltaTime;
            yield return null;
        }
    }

    public IEnumerator WaitForPlayerInput()
    {
        Debug.Log(monsterDeathTextPrompt);
        while (!MonsterDeathInputRecieved())
        {
            
            yield return null;
        }
    }

    private bool SnakeForwardInputReceived()
    {
        return snakeForwardInputCheck;
    }

    private bool MonsterDeathInputRecieved()
    {
        return monsterDeathTextPrompt;
    }

    public void MonsterDeathInputChange()
    {
        monsterDeathTextPrompt = true;
    }

    public void SnakeMGTurnRight()
    {
        if (snakeCanTurn)
        {
            if (snakeMoveDirection == SnakeDirection.UP)
            {
                snakeMoveDirection = SnakeDirection.RIGHT;
            }
            else if (snakeMoveDirection == SnakeDirection.RIGHT)
            {
                snakeMoveDirection = SnakeDirection.DOWN;
            }
            else if (snakeMoveDirection == SnakeDirection.DOWN)
            {
                snakeMoveDirection = SnakeDirection.LEFT;
            }
            else if (snakeMoveDirection == SnakeDirection.LEFT)
            {
                snakeMoveDirection = SnakeDirection.UP;
            }
            snakeCanTurn = false;
        }
    }

    public void SnakeMGTurnLeft()
    {
        if (snakeCanTurn)
        {
            if (snakeMoveDirection == SnakeDirection.UP)
            {
                snakeMoveDirection = SnakeDirection.LEFT;
            }
            else if (snakeMoveDirection == SnakeDirection.RIGHT)
            {
                snakeMoveDirection = SnakeDirection.UP;
            }
            else if (snakeMoveDirection == SnakeDirection.DOWN)
            {
                snakeMoveDirection = SnakeDirection.RIGHT;
            }
            else if (snakeMoveDirection == SnakeDirection.LEFT)
            {
                snakeMoveDirection = SnakeDirection.DOWN;
            }
            snakeCanTurn = false;
        }
    }

    public void StartFeedMGMode()
    {
        currentState = GameState.FEED;
        monster.GetComponent<MonsterScript>().foodAmount -= 1;
        MenuSystemScript.Instance.HideCurrentMenu();
        foreach (GameObject UIelement in UIElements)
        {
            UIelement.SetActive(false);
        }
        monster.transform.position = feedPosition;
        monsterFeedPosition = FeedMGPosition.MIDDLE;
        foodCaught = 0;
        PrepareFeedMode();

        StartCoroutine(StartFeedMG());

    }

    public void PrepareFeedMode()
    {
        for (int i = 0; i < 10; i++)
        {
            Vector3 foodPosition = foodStartingPositions[Random.Range(0, foodStartingPositions.Count)];
            foodObjectsList.Add(Instantiate(foodObject, new Vector3(foodPosition.x, foodPosition.y + i * 2, foodPosition.z), Quaternion.identity));
        }
        if (dirtParent != null)
        {
            dirtParent.SetActive(false);
        }
    }

    public IEnumerator StartFeedMG()
    {
        bool continueFoodMG = true;
        int index = 0;
        int misses = 0;
        do
        {
            foodMGCanMove = true;
            foreach (GameObject food in foodObjectsList)
            {
                food.transform.position += Vector3.down;
            }
            if (foodObjectsList.Count > 0)
            {
                if ((foodObjectsList[index + misses].transform.position.x == -2.5f && foodObjectsList[index + misses].transform.position.y == 0 && monsterFeedPosition == FeedMGPosition.LEFT) ||
                (foodObjectsList[index + misses].transform.position.x == 0 && foodObjectsList[index + misses].transform.position.y == 0 && monsterFeedPosition == FeedMGPosition.MIDDLE) ||
                (foodObjectsList[index + misses].transform.position.x == 2.5f && foodObjectsList[index + misses].transform.position.y == 0 && monsterFeedPosition == FeedMGPosition.RIGHT))
                {
                    foodCaught++;
                    GameObject foodItemForDeletion = foodObjectsList[index + misses];
                    foodObjectsList.Remove(foodItemForDeletion);
                    GameObject.Destroy(foodItemForDeletion);
                }
                else if (foodObjectsList[index + misses].transform.position.y == -1)
                {
                    misses++;
                }

                if (foodObjectsList.Count > 0)
                {
                    if (foodObjectsList.Last().transform.position.y <= -1)
                    {
                        foreach (GameObject food in foodObjectsList)
                        {
                            GameObject.Destroy(food);
                        }
                        //GameObject foodObjectForDeletion = foodObjectsList.Last();
                        //GameObject.Destroy(foodObjectForDeletion);
                        foodObjectsList.Clear();
                    }
                }
            }

            if (foodObjectsList.Count <= 0)
            {
                continueFoodMG = false;
            }
            yield return new WaitForSeconds(1); // might need to move this later
        } while (continueFoodMG);
        monster.GetComponent<MonsterScript>().AddToHunger(foodCaught);
        foodCaught = 0;
        yield return StartCoroutine(monster.GetComponent<MonsterScript>().PlayHappyAnimation());
        ReturnToMainGame();
    }

    public void FoodMGMoveLeft()
    {
        if (foodMGCanMove)
        {
            monster.transform.position = feedLeftPosition;
            monsterFeedPosition = FeedMGPosition.LEFT;
            foodMGCanMove = false;
        }
    }
    public void FoodMGMoveRight()
    {
        if (foodMGCanMove)
        {
            monster.transform.position = feedRightPosition;
            monsterFeedPosition = FeedMGPosition.RIGHT;
            foodMGCanMove = false;
        }
    }
    public void FoodMGMoveMid()
    {
        if (foodMGCanMove)
        {
            monster.transform.position = feedPosition;
            monsterFeedPosition = FeedMGPosition.MIDDLE;
            foodMGCanMove = false;
        }
    }
}
