using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public enum MenuState { NONE, MAIN, CARE, FEED, EXPLORE, STATS, SHOP, OPTIONS, RESET, NOINPUT, NAMEINPUT}

public class MenuSystemScript : MonoBehaviour
{
    [SerializeField] private GameObject currentMonster;
    private MonsterScript monsterScript;
    private Stack<GameObject> menuStack = new Stack<GameObject>();

    public static MenuSystemScript Instance;
    public MenuState currentState;

    [Header("Menus")]
    public GameObject mainMenu;
    public GameObject careMenu;
    public GameObject shopMenu;
    public GameObject optionMenu;
    public GameObject exploreMenu;
    public GameObject resetMenu;
    public GameObject nameInputMenu;

    [Header("Main Menu Options")]
    public GameObject careSelection;
    public GameObject shopSelection;
    public GameObject exploreSelection;
    public GameObject optionSelection;
    public GameObject statSelection;
    public GameObject mainMenuCloseSelection;

    [Header("Care Menu Options")]
    public GameObject feedSelection;
    public GameObject cleanSelection;
    public GameObject petSelection;
    public GameObject careMenuCloseSelection;

    [Header("Shop Menu Options")]
    public GameObject shopFood1;
    public GameObject shopFood2;
    public GameObject shopFood3;
    public GameObject shopFood4;
    public GameObject shopFood5;
    public GameObject shopMenuCloseSelection;

    [Header("Explore Menu Options")]
    public GameObject forestSelection;
    public GameObject caveSelection;
    public GameObject lairSelection;
    public GameObject exploreMenuCloseSelection;

    [Header("Stat Page Objects")]
    public GameObject statPage;
    public TMP_Text nameText;
    public TMP_Text levelText;
    public TMP_Text gutsText;
    public TMP_Text smartsText;
    public TMP_Text pluckText;
    public TMP_Text typeText;
    public TMP_Text HPText;
    public TMP_Text EXPText;
    public TMP_Text EXPToLevelText;

    [Header("Option Menu Options")]
    public GameObject greenSelection;
    public GameObject redSelection;
    public GameObject blueSelection;
    public GameObject purpleSelection;
    public GameObject exitSelection;
    public GameObject optionCloseSelection;

    [Header("Reset Menu Options")]
    public GameObject noSelection;
    public GameObject yesSelection;

    [Header("Naming System Texts")]
    public List<GameObject> namingCharacters; 
    public List<GameObject> namingCharactersSelected;
    public GameObject character1;
    public GameObject character2;
    public GameObject character3;
    public GameObject character4;
    public GameObject character5;
    public GameObject character6;
    public GameObject character7;
    public GameObject character1Selected;
    public GameObject character2Selected;
    public GameObject character3Selected;
    public GameObject character4Selected;
    public GameObject character5Selected;
    public GameObject character6Selected;
    public GameObject character7Selected;
    public GameObject endNamingCharacter;
    public GameObject endNamingCharacterSelected;

    public int currentMainMenuSelection = 0;
    public int currentOptionMenuSelection = 0;
    public int currentCareMenuSelection = 0;
    public int currentExploreMenuSelection = 0;
    public int currentShopMenuSelection = 0;
    public int currentResetMenuSelection = 0;
    public int characterPosition = 0;
    public int characterIndex;
    bool isNamed = false;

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

    private void Start()
    {
        currentState = MenuState.NONE;
        currentMonster = GameObject.FindGameObjectWithTag("Monster");
        monsterScript = currentMonster.GetComponent<MonsterScript>();
    }

    private void Update()
    {
        if (currentMonster == null)
        {
            currentMonster = GameObject.FindGameObjectWithTag("Monster");
            return;
        }

        if (currentState == MenuState.MAIN)
        {
            switch (currentMainMenuSelection)
            {
                case -1:
                    currentMainMenuSelection = 5; break;
                case 0:
                    careSelection.SetActive(true);
                    shopSelection.SetActive(false);
                    exploreSelection.SetActive(false);
                    optionSelection.SetActive(false);
                    statSelection.SetActive(false);
                    mainMenuCloseSelection.SetActive(false);
                    break;
                case 1:
                    careSelection.SetActive(false);
                    shopSelection.SetActive(true);
                    exploreSelection.SetActive(false);
                    optionSelection.SetActive(false);
                    statSelection.SetActive(false);
                    mainMenuCloseSelection.SetActive(false);
                    break;
                case 2:
                    careSelection.SetActive(false);
                    shopSelection.SetActive(false);
                    exploreSelection.SetActive(true);
                    optionSelection.SetActive(false);
                    statSelection.SetActive(false);
                    mainMenuCloseSelection.SetActive(false);
                    break;
                case 3:
                    careSelection.SetActive(false);
                    shopSelection.SetActive(false);
                    exploreSelection.SetActive(false);
                    optionSelection.SetActive(false);
                    statSelection.SetActive(true);
                    mainMenuCloseSelection.SetActive(false);
                    break;
                case 4:
                    careSelection.SetActive(false);
                    shopSelection.SetActive(false);
                    exploreSelection.SetActive(false);
                    optionSelection.SetActive(true);
                    statSelection.SetActive(false);
                    mainMenuCloseSelection.SetActive(false);
                    break;
                case 5:
                    careSelection.SetActive(false);
                    shopSelection.SetActive(false);
                    exploreSelection.SetActive(false);
                    optionSelection.SetActive(false);
                    statSelection.SetActive(false);
                    mainMenuCloseSelection.SetActive(true);
                    break;
                case 6:
                    currentMainMenuSelection = 0;
                    break;
                default:
                    break;
            }
        }
        else if (currentState == MenuState.OPTIONS)
        {
            switch (currentOptionMenuSelection)
            {
                case -1:
                    currentOptionMenuSelection = 5; break;
                case 0:
                    greenSelection.SetActive(true);
                    redSelection.SetActive(false);
                    blueSelection.SetActive(false);
                    purpleSelection.SetActive(false);
                    exitSelection.SetActive(false);
                    optionCloseSelection.SetActive(false);
                    break;
                case 1:
                    greenSelection.SetActive(false);
                    redSelection.SetActive(true);
                    blueSelection.SetActive(false);
                    purpleSelection.SetActive(false);
                    exitSelection.SetActive(false);
                    optionCloseSelection.SetActive(false);
                    break;
                case 2:
                    greenSelection.SetActive(false);
                    redSelection.SetActive(false);
                    blueSelection.SetActive(true);
                    purpleSelection.SetActive(false);
                    exitSelection.SetActive(false);
                    optionCloseSelection.SetActive(false);
                    break;
                case 3:
                    greenSelection.SetActive(false);
                    redSelection.SetActive(false);
                    blueSelection.SetActive(false);
                    purpleSelection.SetActive(true);
                    exitSelection.SetActive(false);
                    optionCloseSelection.SetActive(false);
                    break;
                case 4:
                    greenSelection.SetActive(false);
                    redSelection.SetActive(false);
                    blueSelection.SetActive(false);
                    purpleSelection.SetActive(false);
                    exitSelection.SetActive(true);
                    optionCloseSelection.SetActive(false);
                    break;
                case 5:
                    greenSelection.SetActive(false);
                    redSelection.SetActive(false);
                    blueSelection.SetActive(false);
                    purpleSelection.SetActive(false);
                    exitSelection.SetActive(false);
                    optionCloseSelection.SetActive(true);
                    break;
                case 6:
                    currentOptionMenuSelection = 0; break;
                default:
                    break;
            }
        } else if (currentState == MenuState.CARE)
        {
            switch (currentCareMenuSelection)
            {
                case -1:
                    currentCareMenuSelection = 3; break;
                case 0:
                    feedSelection.SetActive(true);
                    cleanSelection.SetActive(false);
                    petSelection.SetActive(false);
                    careMenuCloseSelection.SetActive(false);
                    break;
                case 1:
                    feedSelection.SetActive(false);
                    cleanSelection.SetActive(true);
                    petSelection.SetActive(false);
                    careMenuCloseSelection.SetActive(false);
                    break;
                case 2:
                    feedSelection.SetActive(false);
                    cleanSelection.SetActive(false);
                    petSelection.SetActive(true);
                    careMenuCloseSelection.SetActive(false);
                    break;
                case 3:
                    feedSelection.SetActive(false);
                    cleanSelection.SetActive(false);
                    petSelection.SetActive(false);
                    careMenuCloseSelection.SetActive(true);
                    break;
                case 4:
                    currentCareMenuSelection = 0;
                    break;
                default: 
                    break;
            }
        } else if (currentState == MenuState.SHOP)
        {
            switch (currentShopMenuSelection)
            {
                case -1:
                    currentShopMenuSelection = 2; break;
                case 0:
                    shopFood1.SetActive(true);
                    shopFood2.SetActive(false);
                    shopMenuCloseSelection.SetActive(false);
                    break;
                case 1:
                    shopFood1.SetActive(false);
                    shopFood2.SetActive(true);
                    shopMenuCloseSelection.SetActive(false);
                    break;
                case 2:
                    shopFood1.SetActive(false);
                    shopFood2.SetActive(false);
                    shopMenuCloseSelection.SetActive(true);
                    break;
                case 3:
                    currentShopMenuSelection = 0; break;
            }
        } else if (currentState == MenuState.EXPLORE)
        {
            switch (currentExploreMenuSelection)
            {
                case -1:
                    currentExploreMenuSelection = 3; break;
                case 0:
                    forestSelection.SetActive(true);
                    caveSelection.SetActive(false);
                    lairSelection.SetActive(false);
                    exploreMenuCloseSelection.SetActive(false);
                    break;
                case 1:
                    forestSelection.SetActive(false);
                    caveSelection.SetActive(true);
                    lairSelection.SetActive(false);
                    exploreMenuCloseSelection.SetActive(false);
                    break;
                case 2:
                    forestSelection.SetActive(false);
                    caveSelection.SetActive(false);
                    lairSelection.SetActive(true);
                    exploreMenuCloseSelection.SetActive(false);
                    break;
                case 3:
                    forestSelection.SetActive(false);
                    caveSelection.SetActive(false);
                    lairSelection.SetActive(false);
                    exploreMenuCloseSelection.SetActive(true);
                    break;
                case 4:
                    currentExploreMenuSelection = 0; break;
            }
        } else if (currentState == MenuState.RESET)
        {
            switch (currentResetMenuSelection)
            {
                case -1:
                    currentResetMenuSelection = 1; break;
                case 0:
                    noSelection.SetActive(true);
                    yesSelection.SetActive(false);
                    break;
                case 1:
                    noSelection.SetActive(false);
                    yesSelection.SetActive(true);
                    break;
                case 2:
                    currentResetMenuSelection = 0;
                    break;
                default:
                    break;
            }
        }
    }

    public void OpenMainMenu()
    {
        currentMainMenuSelection = 0;
        currentState = MenuState.MAIN;
        mainMenu.SetActive(true);
        menuStack.Push(mainMenu);
    }
    public void IncreaseCurrentMainMenuSelection()
    {
        currentMainMenuSelection++;
    }
    public void DecreaseCurrentMainMenuSelection()
    {
        currentMainMenuSelection--;
    }

    public void OpenCareMenu()
    {
        menuStack.Peek().SetActive(false);
        currentCareMenuSelection = 0;
        currentState = MenuState.CARE;
        careMenu.SetActive(true);
        menuStack.Push(careMenu);
    }
    public void IncreaseCurrentCareMenuSelection()
    {
        currentCareMenuSelection++;
    }
    public void DecreaseCurrentCareMenuSelection()
    {
        currentCareMenuSelection--;
    }

    public void OpenShopMenu()
    {
        menuStack.Peek().SetActive(false);
        currentShopMenuSelection = 0;
        currentState = MenuState.SHOP;
        shopMenu.SetActive(true);
        menuStack.Push(shopMenu);
    }
    public void IncreaseCurrentShopMenuSelection()
    {
        currentShopMenuSelection++;
    }
    public void DecreaseCurrentShopMenuSelection()
    {
        currentShopMenuSelection--;
    }
    public void BuyFood()
    {
        if (monsterScript.coins >= 3)
        {
            monsterScript.foodAmount++;
            monsterScript.coins -= 3;
        } else
        {
            StartCoroutine(GameControllerScript.Instance.DisplayRPSText("You don't have enough coins!"));
        }
    }

    public void BuyCleaningSupplies()
    {
        if (monsterScript.coins >= 3)
        {
            monsterScript.cleaningSupplyAmount++;
            monsterScript.coins -= 3;
        } else
        {
            StartCoroutine(GameControllerScript.Instance.DisplayRPSText("You don't have enough coins!"));
        }
    }

    public void OpenExploreMenu()
    {
        menuStack.Peek().SetActive(false);
        currentExploreMenuSelection = 0;
        currentState = MenuState.EXPLORE;
        exploreMenu.SetActive(true);
        menuStack.Push(exploreMenu);
    }
    public void IncreaseCurrentExploreMenuSelection()
    {
        currentExploreMenuSelection++;
    }
    public void DecreaseCurrentExploreMenuSelection()
    {
        currentExploreMenuSelection--;
    }

    public void OpenOptionMenu()
    {
        menuStack.Peek().SetActive(false);
        currentOptionMenuSelection = 0;
        currentState = MenuState.OPTIONS;
        optionMenu.SetActive(true);
        menuStack.Push(optionMenu);
    }
    public void IncreaseCurrentOptionMenuSelection()
    {
        currentOptionMenuSelection++;
    }
    public void DecreaseCurrentOptionMenuSelection()
    {
        currentOptionMenuSelection--;
    }

    public void CloseCurrentMenu()
    {
        if (menuStack.Count == 0) { return; }

        menuStack.Pop().SetActive(false);

        if (menuStack.Count > 0)
        {
            menuStack.Peek().SetActive(true);
            if (menuStack.Peek() == mainMenu)
            {
                currentState = MenuState.MAIN;
            } else if (menuStack.Peek() == careMenu)
            {
                currentState = MenuState.CARE;
            } else if (menuStack.Peek() == optionMenu)
            {
                currentState = MenuState.OPTIONS;
            }
        }
        else if (menuStack.Count == 0)
        {
            currentState = MenuState.NONE;
        }
    }

    public void HideCurrentMenu()
    {
        foreach (var menu in menuStack)
        {
            menu.SetActive(false);
        }
    }

    public void ShowCurrentMenu()
    {
        if (menuStack.Count > 0)
        {
            menuStack.Peek().SetActive(true);
        }
    }

    public void OpenResetMenu()
    {
        menuStack.Peek().SetActive(false);
        currentResetMenuSelection = 0;
        currentState = MenuState.RESET;
        resetMenu.SetActive(true);
        menuStack.Push(resetMenu);
    }

    public void IncreaseCurrentResetMenuSelection()
    {
        currentResetMenuSelection++;
    }

    public void DecreaseCurrentResetMenuSelection()
    {
        currentResetMenuSelection--;
    }

    public void ResetGame()
    {
        monsterScript.SaveOnReset();
        GameControllerScript.Instance.ClearDirt();
        while (menuStack.Count > 0)
        {
            menuStack.Pop().SetActive(false);
        }
        monsterScript.resetGame = true;
        monsterScript.InitializeDefaultMonster();
    }
    public IEnumerator NameMonster()
    {
        Debug.Log("Name Monster Started");
        currentState = MenuState.NAMEINPUT;
        nameInputMenu.SetActive(true);
        float timer = 1f;
        characterPosition = 0;
        int currentCharacterPosition = 0;
        int previousCharacterPosition = 0;
        namingCharacters = new List<GameObject>() { character1, character2, character3, character4, character5, character6, character7, endNamingCharacter };
        namingCharactersSelected = new List<GameObject>() { character1Selected, character2Selected, character3Selected, character4Selected, character5Selected, character6Selected, character7Selected, endNamingCharacterSelected };
        foreach (GameObject character in namingCharacters)
        {
            if (character != namingCharacters[7])
            {
                character.GetComponent<TMP_Text>().text = ((char)95).ToString();
            }
        }
        characterIndex = 95;

        while (!isNamed)
        {
            currentCharacterPosition = characterPosition;
            if (timer > 0f)
            {
                timer -= Time.unscaledDeltaTime;
            } else if (timer <= 0f)
            {
                Blink(namingCharactersSelected[characterPosition]);
                timer = 1f;
            }

            if (currentCharacterPosition != previousCharacterPosition)
            {
                namingCharactersSelected[previousCharacterPosition].SetActive(false);
                previousCharacterPosition = currentCharacterPosition;
            }

            if (characterPosition < 7)
            {
                namingCharacters[characterPosition].GetComponent<TMP_Text>().text = ((char)characterIndex).ToString();
            }

            yield return null;
        }
        nameInputMenu.SetActive(false);
        isNamed = false;
    }

    public void Blink(GameObject toBlink)
    {
        if (toBlink.activeSelf)
        {
            toBlink.SetActive(false);
        } else if (!toBlink.activeSelf)
        {
            toBlink.SetActive(true);
        }
    }

    public void IncreaseCharacterNumber()
    {
        characterIndex++;

        if(characterIndex == 91)
        {
            characterIndex = 95;
        } else if (characterIndex == 96)
        {
            characterIndex = 65;
        }
    }

    public void MoveCharacterRight()
    {
        characterPosition++;
        if(characterPosition > 7)
        {
            characterPosition = 7;
        }
        if (characterPosition < 7)
        {
            characterIndex = (int)namingCharacters[characterPosition].GetComponent<TMP_Text>().text[0];
        }
    }

    public void MoveCharacterLeft()
    {
        characterPosition--;
        if(characterPosition < 0)
        {
            characterPosition = 0;
        }
        if (characterPosition < 7)
        {
            characterIndex = (int)namingCharacters[characterPosition].GetComponent<TMP_Text>().text[0];
        }
    }

    public void FinishNamingCharacter()
    {
        string name = "";
        foreach (GameObject go in namingCharacters)
        {
            if (go.GetComponent<TMP_Text>().text == "_")
            {
                go.GetComponent<TMP_Text>().text = " ";
            }

            if (go != namingCharacters[7])
            {
                name += go.GetComponent<TMP_Text>().text;
            }
        }
        name = name.TrimEnd();

        monsterScript.NameMonster(name);
        isNamed = true;
    }

    public void OpenStatPage()
    {
        currentState = MenuState.STATS;
        statPage.SetActive(true);
        nameText.text = monsterScript.givenName;
        levelText.text = $"LVL: {monsterScript.level}";
        gutsText.text = $"Guts: {monsterScript.currentGuts}";
        smartsText.text = $"Smarts: {monsterScript.currentSmarts}";
        pluckText.text = $"Pluck: {monsterScript.currentPluck}";
        typeText.text = $"{monsterScript.monster.monsterSO.monsterName}";
        HPText.text = $"HP: {monsterScript.maxHealth}";
        EXPText.text = $"EXP: {monsterScript.currentExperience}";
        EXPToLevelText.text = $"EXP to lvl: {monsterScript.experienceToLevel}";
    }

    public void CloseStatPage()
    {
        currentState = MenuState.MAIN;
        statPage.SetActive(false);
    }
}
