using System.Collections.Generic;
using UnityEngine;

public class MiddleButtonScript : MonoBehaviour
{
    public List<Sprite> sprites;
    SpriteRenderer sr;

    MenuState currentState;
    bool isPressed = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        currentState = MenuSystemScript.Instance.currentState;

        currentState = MenuSystemScript.Instance.currentState;

        Vector2 worldPoint;

        //Clicking input
        if (Input.GetMouseButtonDown(0))
        {
            worldPoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(worldPoint, Vector2.zero);

            if (hit.collider != null && hit.collider.gameObject == gameObject)
            {
                isPressed = true;
                OnPress();
            }
        }

        if (Input.GetMouseButtonUp(0) && isPressed)
        {
            isPressed = false;
            OnRelease();
        }

        ////Touchscreen input
        //if (Input.touchCount > 0)
        //{
        //    Touch touch = Input.GetTouch(0);
        //    worldPoint = Camera.main.ScreenToWorldPoint(touch.position);
        //    RaycastHit2D hit = Physics2D.Raycast(worldPoint, Vector2.zero);

        //    if (touch.phase == TouchPhase.Began && hit.collider != null && hit.collider.gameObject == gameObject)
        //    {
        //        isPressed = true;
        //        OnPress();
        //    }
        //    else if ((touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) && isPressed)
        //    {
        //        isPressed = false;
        //        OnRelease();
        //    }
        //}
    }

    private void OnPress()
    {
        if (GameControllerScript.Instance.currentState == GameState.MAIN)
        {
            switch (currentState)
            {
                case MenuState.NONE:
                    MenuSystemScript.Instance.OpenMainMenu();
                    break;
                case MenuState.MAIN:
                    switch (MenuSystemScript.Instance.currentMainMenuSelection)
                    {
                        case 0:
                            MenuSystemScript.Instance.OpenCareMenu();
                            break;
                        case 1:
                            MenuSystemScript.Instance.OpenShopMenu();
                            break;
                        case 2:
                            MenuSystemScript.Instance.OpenExploreMenu();
                            break;
                        case 3:
                            MenuSystemScript.Instance.OpenStatPage();
                            break;
                        case 4:
                            MenuSystemScript.Instance.OpenOptionMenu();
                            break;
                        case 5:
                            MenuSystemScript.Instance.CloseCurrentMenu();
                            break;
                        default:
                            break;
                    }
                    break;
                case MenuState.CARE:
                    switch (MenuSystemScript.Instance.currentCareMenuSelection)
                    {
                        case 0:
                            if (GameObject.FindGameObjectWithTag("Monster").GetComponent<MonsterScript>().foodAmount > 0)
                            {
                                GameControllerScript.Instance.StartFeedMGMode();
                            } else
                            {
                                StartCoroutine(GameControllerScript.Instance.DisplayRPSText("Not enough food!"));
                            }
                            break;
                        case 1:
                            if (GameObject.FindGameObjectWithTag("Monster").GetComponent<MonsterScript>().cleaningSupplyAmount > 0)
                            {
                                GameControllerScript.Instance.StartSnakeGame();
                            }
                            else
                            {
                                StartCoroutine(GameControllerScript.Instance.DisplayRPSText("Not enough cleaning supplies!"));
                            }
                            break;
                        case 2:
                            GameControllerScript.Instance.StartPettingMode();
                            break;
                        case 3:
                            MenuSystemScript.Instance.CloseCurrentMenu();
                            break;
                        default:
                            break;
                    }
                    break;
                case MenuState.SHOP:
                    switch (MenuSystemScript.Instance.currentShopMenuSelection)
                    {
                        case 0:
                            MenuSystemScript.Instance.BuyFood();
                            break;
                        case 1:
                            MenuSystemScript.Instance.BuyCleaningSupplies();
                            break;
                        case 2:
                            MenuSystemScript.Instance.CloseCurrentMenu();
                            break;
                        default:
                            break;
                    }
                    break;
                case MenuState.EXPLORE:
                    switch (MenuSystemScript.Instance.currentExploreMenuSelection)
                    {
                        case 0:
                            if (GameObject.FindGameObjectWithTag("Monster").GetComponent<MonsterScript>().CheckEnergy())
                            {
                                GameControllerScript.Instance.StartExploreMode(0);
                            } 
                            break;
                        case 1:
                            if (GameObject.FindGameObjectWithTag("Monster").GetComponent<MonsterScript>().CheckEnergy())
                            {
                                GameControllerScript.Instance.StartExploreMode(1);
                            }
                            break;
                        case 2:
                            if (GameObject.FindGameObjectWithTag("Monster").GetComponent<MonsterScript>().CheckEnergy())
                            {
                                GameControllerScript.Instance.StartExploreMode(2);
                            }
                            break;
                        case 3:
                            MenuSystemScript.Instance.CloseCurrentMenu();
                            break;
                        default:
                            break;
                    }
                    break;
                case MenuState.STATS:
                    MenuSystemScript.Instance.CloseStatPage();
                    break;
                case MenuState.OPTIONS:
                    switch (MenuSystemScript.Instance.currentOptionMenuSelection)
                    {
                        case 0:
                            PaletteManagerScript.Instance.SetDefaultPalette();
                            break;
                        case 1:
                            PaletteManagerScript.Instance.SetRedPalette();
                            break;
                        case 2:
                            PaletteManagerScript.Instance.SetBluePalette();
                            break;
                        case 3:
                            PaletteManagerScript.Instance.SetPurplePalette();
                            break;
                        case 4:
                            MenuSystemScript.Instance.OpenResetMenu();
                            break;
                        case 5:
                            MenuSystemScript.Instance.CloseCurrentMenu();
                            break;
                        default:
                            break;
                    }
                    break;
                case MenuState.RESET:
                    switch (MenuSystemScript.Instance.currentResetMenuSelection)
                    {
                        case 0:
                            MenuSystemScript.Instance.CloseCurrentMenu();
                            break;
                        case 1:
                            MenuSystemScript.Instance.ResetGame();
                            break;
                        default: break;
                    }
                    break;
                case MenuState.NAMEINPUT:
                    if (MenuSystemScript.Instance.characterPosition != 7)
                    {
                        MenuSystemScript.Instance.IncreaseCharacterNumber();
                    } else if (MenuSystemScript.Instance.characterPosition == 7)
                    {
                        MenuSystemScript.Instance.FinishNamingCharacter();
                    }
                    break;
                default:
                    break;
            }
        } else if (GameControllerScript.Instance.currentState == GameState.RPSWAITINGFORINPUT)
        {
            GameControllerScript.Instance.MakeChoice("Paper");
        }
        else if (GameControllerScript.Instance.currentState == GameState.FEED)
        {
            GameControllerScript.Instance.FoodMGMoveMid();
        } 
        else if (GameControllerScript.Instance.currentState == GameState.CLEAN)
        {
            GameControllerScript.Instance.snakeForwardInputCheck = true;
        }
        else if (GameControllerScript.Instance.currentState == GameState.MONSTERDEATH)
        {
            GameControllerScript.Instance.MonsterDeathInputChange();
        }
  
        sr.sprite = sprites[1];
        PaletteManagerScript.Instance.ApplyTheme();
    }

    private void OnRelease()
    {
        sr.sprite = sprites[0];
    }
}
