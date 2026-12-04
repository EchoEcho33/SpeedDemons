using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class CursorBehavior : MonoBehaviour
{
    // copied from a tutorial - gianluca
    
    private Vector2 movement;
    [SerializeField] private float cursorSpeed;

    private float screenEdgeThreshold = .02f;
    public bool objectSelected = false;
    public GameObject playerSelection;

    public static EventHandler DoneSelectingEvent;

    void Update()
    {
        // Don't allow the cursor past the edge of the screen!
        var viewportPosition = Camera.main.WorldToViewportPoint(transform.position);
        if ((viewportPosition.x < screenEdgeThreshold && movement.x < 0) ||
            (viewportPosition.x > 1 - screenEdgeThreshold && movement.x > 0) ||
            (viewportPosition.y < screenEdgeThreshold && movement.y < 0) ||
            (viewportPosition.y > 1 - screenEdgeThreshold && movement.y > 0))
            return;

        // Moves the cursor
        transform.Translate(new Vector3(movement.x, movement.y, 0f) * cursorSpeed/1000);
        // UnityEngine.Debug.Log("There are currently " + PlayerInput.all.Count + " players.");
    }

    public void OnCursorMove(InputAction.CallbackContext context)
    {
        if (context.phase != InputActionPhase.Canceled && !objectSelected)
            movement = context.ReadValue<Vector2>();
        else  // Released button!
            movement = Vector2.zero;
    }


    public void OnSelectButton (InputAction.CallbackContext context)
    {
        print("sent selection");
        if (context.phase == InputActionPhase.Started)
        {
            

            RaycastHit target;
            
            if(Physics.Raycast(transform.position, Vector3.back, out target, 1000f, LayerMask.GetMask("SelectableUI")))
            {
                if (!objectSelected)
                {
                    objectSelected = true;
                    playerSelection = target.transform.gameObject;
                    Character selectedCharacter = playerSelection.GetComponent<CharButton>().targetCharacter;  
                    // only one device is ever paired to a cursor, so this is probably fine
                    InputDevice cursorDevice = gameObject.GetComponent<PlayerInput>().user.pairedDevices[0];
                    
                    RacerSelection choice = new RacerSelection();
                    choice.character = selectedCharacter;
                    choice.kart = selectedCharacter.getDefaultKart();
                    
                    GameManager.Instance.LocalRacerSelections.Add(cursorDevice, choice);
                    return;
                }
            }

            print(target.transform.gameObject);

            //what?
        }
    }


}