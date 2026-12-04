using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Users;

public class CursorManager : MonoBehaviour
{
    [SerializeField] private GameObject cursorPrefab;
    private List<GameObject> cursors;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cursors = new List<GameObject>(GameManager.Instance.JoinedInputDevices.Count);
        foreach (InputDevice device in GameManager.Instance.JoinedInputDevices)
        {
            //TODO: figure out default spawn location
            //TODO: super big; disconnect controllers from their users! ensure that nothing is queued so we dont get errors later
            GameObject cursorObject = Instantiate(cursorPrefab); 
            cursors.Add(cursorObject);
            
            cursorObject.GetComponent<PlayerInput>().user.UnpairDevices();
            cursorObject.GetComponent<PlayerInput>().SwitchCurrentControlScheme(device is Gamepad ? "Gamepad" : "Keyboard");
            InputUser.PerformPairingWithDevice(device, cursorObject.GetComponent<PlayerInput>().user);
            
            
        }
    }

}
