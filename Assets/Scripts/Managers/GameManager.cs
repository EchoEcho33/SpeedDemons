using System.Collections.Generic;
using System.Linq.Expressions;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public enum GameState
{
    MainMenu,
    Lobby,
    WaitingToStart,
    InMatch,
    FinishedMatch,
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set;}

    public List<InputDevice> InputsInUse { get; private set; }
    public Queue<InputDevice> JoinedInputDevices;
    
    public Dictionary<InputDevice, RacerSelection> LocalRacerSelections { get; private set; }
    
    public GlobalRaceUI UIManager { get; private set;}
    
    // player ui will be instantiated as a child of this for organization purposes
    
    public AudioManager audioManager { get; private set;}
    
    [SerializeField]
    public GameObject inputManagerPrefab;
    
    [SerializeField]
    private GlobalRaceUI GlobalUIManagerPrefab;
    
    [SerializeField]
    public GameObject AudioManagerPrefab;
    
    [SerializeField] 
    public GameObject cameraPrefab;
        
    [SerializeField] 
    public GameObject cinemachineCameraPrefab;

    /// <summary>
    /// The default game state when the game manager is initialized.
    /// Should be set to WaitingToStart in track scenes, or MainMenu for the title screen.
    /// </summary>
    public GameState startingGameState = GameState.Lobby;
    
    // default to multiplayer
    [SerializeField] public int numPlayers;
    [SerializeField] public int aiRacers;

    public GameState GameState { get; private set; }

    public List<PlayerController> LocalRacers = new();

    public RacerSelection Player1 {get; private set;}
    public RacerSelection Player2 {get; private set;}
    
    private List<RacerController> _racers = new();
    public List<RacerController> Racers => new(_racers);
    
    [Header("Databases")]
    [SerializeField]
    public List<Item> items;
    // Sorted Item Lists
    private List<Item> commonItems = new List<Item>();
    private List<Item> uncommonItems = new List<Item>();
    private List<Item> rareItems = new List<Item>();

    [SerializeField]
    public List<Character> characters;

    [SerializeField]
    public List<Kart> karts;

    public string ScenePath {get; private set;}
    // for cinemachine brain channel setup
    [HideInInspector]
    public int currentCameraChannel = 1; 
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        
        InputsInUse = new List<InputDevice>();
        JoinedInputDevices = new Queue<InputDevice>();
        LocalRacerSelections = new();

    }

    private void Start()
    {
        // For testing purposes, the default value forces a match to start.
        SetGameState(startingGameState);

        // Divide Items into Categories
        foreach (Item item in items)
        {
            switch (item.getItemRarity())
            {
                case Item.Rarity.COMMON:
                    commonItems.Add(item);
                    break;
                case Item.Rarity.UNCOMMON:
                    uncommonItems.Add(item);
                    break;
                case Item.Rarity.RARE:
                    rareItems.Add(item);
                    break;
                default:
                    commonItems.Add(item);
                    break;
            }
        }
    }

    public void SetGameState(GameState newGameState)
    {
        GameState = newGameState;
        HandleGameStateSet();
    }

    private void HandleGameStateSet()
    {
        switch (GameState)
        {
            case GameState.MainMenu:
                HandleGameStateSetMainMenu();
                break;
            
            case GameState.Lobby:
                HandleGameStateSetLobby();
                break;
            
            case GameState.WaitingToStart:
                HandleGameStateSetWaitingToStart();
                break;
            
            case GameState.InMatch:
                HandleGameStateSetInMatch();
                break;
            
            case GameState.FinishedMatch:
                HandleGameStateSetFinishedMatch();
                break;
        }
    }

    private void HandleGameStateSetMainMenu()
    {
        
    }

    private void HandleGameStateSetLobby()
    {
        
    }

    private void HandleGameStateSetWaitingToStart()
    {
        ResetRaceSession();
        InitializeManagers();

        
        
        for (int i = 0; i < numPlayers; i++)
        {
            GameObject playerControllerObject = new GameObject("PlayerController");
            LocalRacers.Insert(i, playerControllerObject.AddComponent<PlayerController>());
            _racers.Add(LocalRacers[i]);
        }
        
        
        // TODO: AI Racers
        
        int racerCount = aiRacers;
        while (racerCount > 0)
        {
            GameObject aiControllerObject = new GameObject("AI Controller " + (racerCount));
            AIController aiController = aiControllerObject.AddComponent<AIController>();
            _racers.Add(aiController);
            racerCount--;
        }
        SetGameState(GameState.InMatch);
    }

    private void HandleGameStateSetInMatch()
    {
        RaceManager.Instance.StartRace();
    }

    private void HandleGameStateSetFinishedMatch()
    {
        SceneManager.LoadSceneAsync("Scenes/Main/StartMenu");
        SetGameState(GameState.MainMenu);
    }
    
    private void InitializeManagers()
    {
        UIManager = Instantiate(GlobalUIManagerPrefab);
        GameObject audioManagerObject = Instantiate(AudioManagerPrefab);
        
        audioManager = audioManagerObject.GetComponent<AudioManager>();
    }
    
    public List<RacerController> GetRacers()
    {
        return new List<RacerController>(_racers);
    }

    public Item GetRandomItem(int ranking = 3)
    {
        // Scale Rates Based On Ranking
        int commonRate = (int)(85.5 - (-9.5 * ranking));
        int uncommonRate = (int)(2 + (ranking * 15.2) + (System.Math.Pow(ranking, 2) * -1.8));

        // RNG Generator
        int rnjesus = Random.Range(0, 100);

        if (rnjesus < commonRate)
        {
            // Common Items
            return commonItems[Random.Range(0, commonItems.Count)];
        }
        else if (rnjesus >= commonRate && rnjesus < commonRate + uncommonRate)
        {
            // Uncommon Items
            return uncommonItems[Random.Range(0, uncommonItems.Count)];
        }
        else if (rnjesus >= commonRate + uncommonRate)
        {
            // Rare Items 
            Item item = rareItems[Random.Range(0, rareItems.Count)];

            // Loop Until New Item if #1 Player Gets Feather
            if (ranking == 1)
            {
                while (item.getItemId().Equals("Thunderbird Feather"))
                {
                    item = rareItems[Random.Range(0, rareItems.Count)];
                }

            }

            return item;
        }

        // Something went horribly wrong, just choose anything
        return items[Random.Range(0, items.Count)];
    }

    // Singleplayer case
    public void SelectCharactersAndKarts(RacerSelection player1)
    {
        Player1 = player1;
    }

    // Multiplayer case
    public void SelectCharactersAndKarts(RacerSelection player1, RacerSelection player2)
    {
        Player1 = player1;
        Player2 = player2;
    }
    
    // cleanup func for all the new variables
    private void ResetRaceSession()
    {
        foreach (RacerController racer in _racers)
        {
            if (racer != null)
                Destroy(racer.gameObject);
        }

        _racers.Clear();
        LocalRacers.Clear();
        currentCameraChannel = 1;
        InputsInUse.Clear();
    }

    public void LoadScene(string ScenePath)
    {
        this.ScenePath = ScenePath;
        SceneManager.LoadSceneAsync("Scenes/Main/SceneLoader");
    }
}