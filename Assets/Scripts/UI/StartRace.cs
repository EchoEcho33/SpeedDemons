using UnityEngine;
using UnityEngine.InputSystem;

public class StartRace : MonoBehaviour
{
    [SerializeField]
    CharSelect UIController;
    
    [SerializeField] private CursorManager cursorManager;

    public void begin()
    {
        
        foreach (GameObject cursor in cursorManager.cursors)
        {
            if (!cursor.GetComponent<CursorBehavior>().objectSelected)
            {
                print("missing character selections");
                return; 
            } 
        }

        /*
        foreach (GameObject cursor in cursorManager.cursors)
        {
            cursor.GetComponent<PlayerInput>().user.UnpairDevices();
        }*/
        
        GameManager.Instance.LoadScene("Scenes/MAIN/MainRace");    
        
    }
}
