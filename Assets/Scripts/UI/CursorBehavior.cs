using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CursorBehavior : MonoBehaviour
{
    // copied from a tutorial - gianluca
    
    private Vector2 movement;
    [SerializeField] private float cursorSpeed;

    private float screenEdgeThreshold = .02f;
    public bool objectSelected = false;
    public GameObject playerSelection;
    
    public InputDevice InputDevice { get; set; }

    public static EventHandler DoneSelectingEvent;

    void Update()
    {
        // Don't allow the cursor past the edge of the screen!
        /*var viewportPosition = Camera.main.WorldToViewportPoint(transform.position);
        if ((viewportPosition.x < screenEdgeThreshold && movement.x < 0) ||
            (viewportPosition.x > 1 - screenEdgeThreshold && movement.x > 0) ||
            (viewportPosition.y < screenEdgeThreshold && movement.y < 0) ||
            (viewportPosition.y > 1 - screenEdgeThreshold && movement.y > 0))
            return;
            */

        // Moves the cursor
        transform.Translate(new Vector3(movement.x, movement.y, 0f) * cursorSpeed/1000);
        // UnityEngine.Debug.Log("There are currently " + PlayerInput.all.Count + " players.");
    }

    public void OnCursorMove(InputAction.CallbackContext context)
    {
        if (context.phase != InputActionPhase.Canceled)
            movement = context.ReadValue<Vector2>();
        else  // Released button!
            movement = Vector2.zero;
    }


    public void OnSelectButton (InputAction.CallbackContext context)
    {
            print("sent ray");
            Vector2 cursorPosition = this.transform.position;
            
            List<RaycastResult> results = new();
            if (EventSystem.current)
            {
                PointerEventData pointerData = new PointerEventData(EventSystem.current){ position = cursorPosition };
                EventSystem.current.RaycastAll(pointerData, results);    
            }
            else
            {
                return;
            }
            

            

            foreach (RaycastResult target in results)
            {
                CharButton pressed = target.gameObject.GetComponent<CharButton>();
                if (pressed != null)
                {
                    objectSelected = true;
                    playerSelection = target.gameObject;
                    Character selectedCharacter = playerSelection.GetComponent<CharButton>().targetCharacter;
                    if (selectedCharacter != null)
                    {
                        // only one device is ever paired to a cursor, so this is probably fine
                        pressed.PopulateInfo();
                        
                        InputDevice cursorDevice = InputDevice;

                        if (cursorDevice == null)
                        {
                            Debug.LogError("no device on cursor.");
                            return;
                        }

                        RacerSelection choice = new RacerSelection();
                        choice.character = selectedCharacter;
                        choice.kart = selectedCharacter.getDefaultKart();

                        GameManager.Instance.LocalRacerSelections[cursorDevice] = choice;
                        break;
                    }
                   
                }

                Button uiButton = target.gameObject.GetComponent<Button>();
                if (uiButton != null)
                {
                    uiButton.onClick.Invoke();
                    print("used ui");
                    break;
                }
            }
    }


}