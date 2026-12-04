using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CursorManager : MonoBehaviour
{
    [SerializeField] private GameObject cursorPrefab;
    [SerializeField] private GameObject canvas; 
    public List<GameObject> cursors { get; private set; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cursors = new List<GameObject>(GameManager.Instance.JoinedInputDevices.Count);
        foreach (InputDevice device in GameManager.Instance.JoinedInputDevices)
        {
            //TODO: figure out default spawn location
             
            
            GameObject cursorObject = Instantiate(cursorPrefab, canvas.transform.position, canvas.transform.rotation, canvas.transform);
            CursorBehavior cursorBehavior = cursorObject.GetComponent<CursorBehavior>();
            cursorBehavior.InputDevice = device;
            
            // making it random so they're diff colors
            Color randomColor = new Color(Random.Range(0F,1F), Random.Range(0, 1F), Random.Range(0, 1F));
            cursorObject.GetComponent<Image>().color = randomColor; 
                
            cursors.Add(cursorObject);
            
            PlayerInput playerInput = cursorObject.GetComponent<PlayerInput>();

            string controlScheme = device is Gamepad ? "Gamepad" : "Keyboard";

            playerInput.SwitchCurrentControlScheme(controlScheme, device);
            
        }
    }

}
