using System;
using System.Collections.Generic;
using System.Linq;
using FMODUnity;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Users;
using InputDevice = UnityEngine.InputSystem.InputDevice;
using Random = UnityEngine.Random;

[ExecuteAlways]
public class RaceManager : MonoBehaviour
{
    [Header("Level")]
    [SerializeField]
    private StartFinishCheckpoint startFinishCheckpoint;
    
    private List<TrackCheckpoint> trackCheckpoints = new();
    
    [SerializeField]
    private List<StartingGridSpot> startingGrid;

    [Header("Race Info")]
    [SerializeField]
    private List<RacerSelection> racerSelections;

    [SerializeField]
    private RacerState[] racerRankings;
    
    private List<int> excludedStartingGridSpots = new();
    
    private List<RacerState> racerStates = new();
    
    public Action OnRaceStart;

    [SerializeField] public int maxLaps = 3;

    [SerializeField] public int countdownTimer = 3;
    [SerializeField] private float itemRespawnTime = 10.0f;
    
    private List<RacerState> finishedRacers = new();
    
    private List<RacerState> finishedPlayerRacers = new();
    
    public static RaceManager Instance { get; private set; }

    [Header("Player UI")] [SerializeField] private GameObject PlayerUIPrefab; 
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        
        if (!GameManager.Instance) return;
        
        // StoreCheckpoints();
    }

    private void Start()
    {
        GameManager.Instance.SetGameState(GameState.WaitingToStart);
        StoreCheckpoints();
    }
    
/*#if UNITY_EDITOR
    private void OnEnable()
    {
        if (Instance != null && Instance != this)
        {
            DestroyImmediate(gameObject);
            return;
        }

        Instance = this;
        StoreCheckpoints();
    }

    private void OnDisable()
    {
        if (Instance == this) Instance = null;
    }
#endif*/
    
    public void StartRace()
    {
        if (racerSelections.Count == 0) return;

        enabled = false;
        
        List<RacerController> racerControllers = GameManager.Instance.GetRacers();
        int racerCount = racerControllers.Count;
        racerRankings = new RacerState[racerControllers.Count];
        
        for (int i = 0; i < GameManager.Instance.numPlayers; i++)
        {
            int startingGridSpot = GetStartingGridSpot(racerCount);
            
            // TODO: There is no multi character select right now, so all players get the same character. 
            RacerSelection localRacerSelection = GameManager.Instance.LocalRacerSelections[GameManager.Instance.JoinedInputDevices.Peek()];
            
            
            if (localRacerSelection.kart == null || localRacerSelection.character == null)
            {
                Debug.LogError("Player" + i + "Character Selection not found.");
                localRacerSelection = racerSelections[0];
            }
            (Character localCharacter, Kart localKart, RacerState localRacerState) = SpawnRacer(localRacerSelection, startingGridSpot, true);
            
            PlayerController player = GameManager.Instance.LocalRacers[i];
            player.AssignCharacterAndKart(localCharacter, localKart);
            player.MainCamera = localKart.kartObject.GetComponent<PlayerInput>().camera;
            
            // per player ui setup
            player.playerUI = Instantiate(PlayerUIPrefab).GetComponent<RaceUI>();
            player.playerUI.playerCamera = player.MainCamera;
            player.playerUI.UpdatePortrait(player.Character.CharacterPortrait);
            player.playerUI.viewport.gameObject.SetActive(false);
            player.playerUI.player = player;
            
            player.AssignRacerState(localRacerState);
            
            player.immobileDuration = countdownTimer;
            player.preventMovement = true;
            
            racerControllers.Remove(player);
        }
        
        // must instantiate inputmanager only after all cameras are created, otherwise splitscreen breaks
        PlayerInputManager inputManager = Instantiate(GameManager.Instance.inputManagerPrefab).GetComponent<PlayerInputManager>();
        inputManager.splitScreen = true;
        
        // start after the local selections
        int racerSelectionIndex = GameManager.Instance.numPlayers;
            
        GameManager.Instance.UIManager.StartCoroutine("TickCountdown", countdownTimer);
        foreach (RacerController racer in racerControllers)
        {
            int startingGridSpot = GetStartingGridSpot(racerCount);
                
            // TODO: make a preset of ai characters, just so we don't 
            (Character character, Kart kart, RacerState racerState) = SpawnRacer(racerSelections[racerSelectionIndex], startingGridSpot, false);
            racer.AssignCharacterAndKart(character, kart);
            racer.AssignRacerState(racerState);
                
            racer.immobileDuration = countdownTimer;
            racer.preventMovement = true;
                
            racerSelectionIndex++;
        }
        
        OnRaceStart?.Invoke();
        enabled = true;
    }

    private (Character, Kart, RacerState) SpawnRacer(RacerSelection racerSelection, int startingGridIndex, bool isPlayer)
    {
        Character character = Instantiate(racerSelection.character);
        Kart kart = Instantiate(racerSelection.kart);
        StartingGridSpot startingGridSpot = startingGrid[startingGridIndex];
        
        // Initialize kart + character.
        // - Gianluca
        // The racerselection should eventually contain a new field that holds the input preference of this player for 4 players. 
        GameObject kartObject = Instantiate(kart.kartPrefab, startingGridSpot.GetSpawnPoint(), kart.kartPrefab.transform.rotation);
        if (!isPlayer)
        {
            kartObject.GetComponent<PlayerInput>().enabled = false;
            Destroy(kartObject.GetComponent<PlayerInput>());
        }
        
        GameObject characterSlot = kartObject.transform.Find("Model").Find("CharacterSocket").gameObject; // Finds Kart Model and Character Socket to Place Character
        GameObject characterObject = Instantiate(character.characterPrefab, Vector3.zero, character.characterPrefab.transform.rotation); // TODO: Mike - The rotation of the character is currently just based on the prefab. 
        characterObject.transform.SetParent(characterSlot.transform, false);
        character.characterObject = characterObject;
        kart.kartObject = kartObject;
        
        // setup camera for players. effectively equal to InitializeCamera, which was a method that was only ever called once.
        // moved it here to prevent race conditions. - Gianluca
        if (isPlayer)
        {
         
            if (GameManager.Instance.JoinedInputDevices.Any())
            {
                // ensures singleplayer works
                print(GameManager.Instance.JoinedInputDevices.Peek());
                
                // kartObject.GetComponent<PlayerInput>().user.UnpairDevices();
                InputDevice device = GameManager.Instance.JoinedInputDevices.Dequeue(); 
                
                PlayerInput playerInput = kartObject.GetComponent<PlayerInput>();
                string controlScheme = device is Gamepad ? "Gamepad" : "Keyboard";

                playerInput.SwitchCurrentControlScheme(controlScheme, device);
                
                // kartObject.GetComponent<PlayerInput>().SwitchCurrentControlScheme(device is Gamepad ? "Gamepad" : "Keyboard");
                // InputUser.PerformPairingWithDevice(device, kartObject.GetComponent<PlayerInput>().user);
            }
            
            GameObject cameraObject = Instantiate(GameManager.Instance.cameraPrefab);
            Camera mainCamera = cameraObject.GetComponent<Camera>();
            kartObject.GetComponent<PlayerInput>().camera = mainCamera; 
            
            CinemachineBrain brain = mainCamera.GetComponent<CinemachineBrain>();
    
            GameObject cinemachineCameraObject = Instantiate(GameManager.Instance.cinemachineCameraPrefab);
            CinemachineCamera cinemachine = cinemachineCameraObject.GetComponent<CinemachineCamera>();
            
            cinemachine.Follow = kart.kartObject.transform;

            // audio stuff
            // TODO: with splitscreen, should all have an audio listener? - gianluca
            mainCamera.GetComponent<StudioListener>().SetAttenuationObject(mainCamera.gameObject);
            
            brain.ChannelMask = indexChannel(GameManager.Instance.currentCameraChannel);
            cinemachine.OutputChannel = indexChannel(GameManager.Instance.currentCameraChannel);

            GameManager.Instance.currentCameraChannel++;
        }
        
        // Setup racer state.
        GameObject racerObject = new GameObject($"Racer_{startingGridIndex}");
        RacerState racerState = racerObject.AddComponent<RacerState>();
        racerState.name = $"RacerState_{startingGridIndex}";
        racerState.SetRanking(startingGridIndex + 1);
        racerState.StartRace(startFinishCheckpoint);
        racerState.selectedCharacter = racerSelection.character;
        racerState.selectedKart = racerSelection.kart;
        
        // Assign racer state to character.
        racerStates.Add(racerState);
        racerRankings[startingGridIndex] = racerState;

        kartObject.tag = isPlayer ? "Player" : "AI";
        
        return (character, kart, racerState);
    }

    public void FixedUpdate()
    {
        if (racerRankings == null || racerRankings.Length == 0) return;
        
        racerRankings[0].UpdateRaceProgress();
        int index = 1;
        while (index < racerRankings.Length)
        {
            if (!racerRankings[index]) return;
            
            if (!racerRankings[index].CompareRacerProgress(racerRankings[index - 1]))
            {
                int originalIndex = index;
                int i = index;
                while (i > 0 && !racerRankings[i].CompareRacerProgress(racerRankings[i - 1]))
                {
                    (racerRankings[i] , racerRankings[i - 1]) = (racerRankings[i - 1], racerRankings[i]);
                    i--;
                }

                for (int j = i; j <= originalIndex; j++)
                {
                    racerRankings[j].SetRanking(j + 1);
                }
            }
            
            index++;
        }
    }

    public void FinishRace(RacerState racerState)
    {
        finishedRacers.Add(racerState);
        DontDestroyOnLoad(racerState);

        if (racerState.RacerController is PlayerController playerController)
        {
            finishedPlayerRacers.Add(racerState);

            if (finishedPlayerRacers.Count >= GameManager.Instance.numPlayers)
            {
                FinishRaceTimer();
            }
        }
    }

    private async void FinishRaceTimer()
    {
        for (int seconds = 10; seconds > 0; seconds--)
        {
            GameManager.Instance.UIManager.TickTimer(seconds);
            await Awaitable.WaitForSecondsAsync(1.0f, destroyCancellationToken);
        }
        
        GameManager.Instance.finishedRacerStates = finishedRacers;
        GameManager.Instance.UIManager.TickTimer(1);
        GameManager.Instance.SetGameState(GameState.FinishedMatch);
    }

    public void StoreCheckpoints()
    {
        if (startFinishCheckpoint == null) return;
        
        trackCheckpoints.Clear();
        trackCheckpoints.Add(startFinishCheckpoint);
        TrackCheckpoint currCheckpoint = startFinishCheckpoint.nextCheckpoint;

        int checkpointCounter = 0;
        startFinishCheckpoint.CheckpointID = checkpointCounter;
        while (currCheckpoint != startFinishCheckpoint)
        {
            trackCheckpoints.Add(currCheckpoint);
            currCheckpoint.CheckpointID = ++checkpointCounter;
            currCheckpoint = currCheckpoint.nextCheckpoint;
        }
    }

    public TrackCheckpoint GetCheckpoint(int id)
    {
        if (id < 0 || trackCheckpoints.Count <= id) return null;
        
        return trackCheckpoints[id];
    }

    public void RespawnSelf(GameObject gameObject)
    {
        StartCoroutine(RespawnTimer(gameObject));
    }

    private IEnumerator<WaitForSeconds> RespawnTimer(GameObject gameObject)
    {
        yield return new WaitForSeconds(itemRespawnTime);
        gameObject.SetActive(true);
    }

    private int GetStartingGridSpot(int racerCount)
    {
        int range = racerCount - excludedStartingGridSpots.Count;
        if (range <= 0)
        {
            Debug.LogError("No free starting Grid spots! Returning 0");
            return 0;
        }
        
        int result = Random.Range(0, range);
        foreach (int spot in excludedStartingGridSpots)
        {
            if (result < spot) break;
            result++;
        }
        
        excludedStartingGridSpots.Add(result);
        excludedStartingGridSpots.Sort();
        return result;
    }
    
    /*
     * The output channel is an enum and manually indexing was not working.
     * This is an ugly switch statement that takes our value and turns it into the appropriate channel.
     * There will only be 4 players so there's 4 cases.
     * idk why standard indexing doesn't work, but this does.
     * - Gianluca
     */
    private OutputChannels indexChannel(int index)
    {
        switch (index)
        {
            case 1:
                return OutputChannels.Channel01;
            case 2:
                return OutputChannels.Channel02;
            case 3:
                return OutputChannels.Channel03;
            case 4:
                return OutputChannels.Channel04;
            default:
                return OutputChannels.Default;
        }
    }

    public List<RacerState> GetRacerStates()
    {
        return racerStates;
    }
}