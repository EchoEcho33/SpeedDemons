using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGameStart : MonoBehaviour
{

    private void StartGame()
    {
        SceneManager.sceneLoaded += LoadTestTrack;
        GameManager.Instance.SetGameState(GameState.Lobby);
        GameManager.Instance.LoadScene("Scenes/Main/CharacterSelect");
    }

    public void InputSelect()
    {
        GameManager.Instance.LoadScene("Scenes/MAIN/InputSelect");
    }

    public void ReturnToMenu()
    {
        GameManager.Instance.SetGameState(GameState.MainMenu);
        GameManager.Instance.LoadScene("Scenes/MAIN/StartMenu");
    }

    public void Credits()
    {
        GameManager.Instance.LoadScene("Scenes/MAIN/Credits");
    }

    public void StartLocalMultiplayer()
    {
        // TODO: add UI to set number of players. defaults to whatever is set in gamemanager rn
        // - gianluca
        StartGame();
        
        // TODO: need to test, but this is what should handle # of local players
        GameManager.Instance.numPlayers = GameManager.Instance.JoinedInputDevices.Count;
        if (GameManager.Instance.numPlayers == 1)
        {
            GameManager.Instance.aiRacers = 4;
        }
        else
        {
            GameManager.Instance.aiRacers = 1;
        }
        
        print("opened charselect");
    }
    
    public void LoadTestTrack(Scene scene, LoadSceneMode mode)
    {
        
        SceneManager.sceneLoaded -= LoadTestTrack;
    }
}
