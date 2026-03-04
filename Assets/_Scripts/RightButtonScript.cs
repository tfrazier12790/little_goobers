using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class RightButtonScript : MonoBehaviour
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
                    break;
                case MenuState.MAIN:
                    MenuSystemScript.Instance.IncreaseCurrentMainMenuSelection();
                    break;
                case MenuState.CARE:
                    MenuSystemScript.Instance.IncreaseCurrentCareMenuSelection();
                    break;
                case MenuState.SHOP:
                    MenuSystemScript.Instance.IncreaseCurrentShopMenuSelection();
                    break;
                case MenuState.EXPLORE:
                    MenuSystemScript.Instance.IncreaseCurrentExploreMenuSelection();
                    break;
                case MenuState.OPTIONS:
                    MenuSystemScript.Instance.IncreaseCurrentOptionMenuSelection();
                    break;
                case MenuState.RESET:
                    MenuSystemScript.Instance.IncreaseCurrentResetMenuSelection();
                    break;
                case MenuState.NAMEINPUT:
                    MenuSystemScript.Instance.MoveCharacterRight();
                    break;
                default:
                    break;
            }
        }
        else if (GameControllerScript.Instance.currentState == GameState.RPSWAITINGFORINPUT)
        {
            GameControllerScript.Instance.MakeChoice("Scissors");
        }
        else if (GameControllerScript.Instance.currentState == GameState.PET)
        {
            GameControllerScript.Instance.PettingMinigameRightButtonHit();
        }
        else if (GameControllerScript.Instance.currentState == GameState.CLEAN)
        {
            GameControllerScript.Instance.SnakeMGTurnRight();
        }
        else if (GameControllerScript.Instance.currentState == GameState.FEED)
        {
            GameControllerScript.Instance.FoodMGMoveRight();
        }
        
        sr.sprite = sprites[1];
    }

    private void OnRelease()
    {
        sr.sprite = sprites[0];
    }
}
