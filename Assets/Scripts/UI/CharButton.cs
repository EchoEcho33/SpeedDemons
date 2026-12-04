using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;

public class CharButton : Button
{

    private CharSelect UIController;

    [SerializeField]
    private CursorManager cursorManager;  
    
    public Character targetCharacter { get; private set; }
    private TextMeshProUGUI abilityNameBox, abilityDescBox, kartStatsBox;
    private Image abilityIconBox, speedRating, accelRating, brakeRating, dragRating;
    private GameObject modelLocation;
    public void GetInfo
        (CharSelect canvasObject, Character c, TextMeshProUGUI ability, TextMeshProUGUI abilityDesc,  Image abilityIcon, TextMeshProUGUI kartStats, GameObject mLocation,
            Image speed, Image accel, Image brake, Image drag)
    {
        UIController = canvasObject;
        targetCharacter = c;
        this.image.sprite = c.PolaroidBG;
        
        abilityNameBox = ability;
        abilityDescBox = abilityDesc;
        abilityIconBox = abilityIcon;
        kartStatsBox = kartStats;
        modelLocation = mLocation;
        
        speedRating = speed;
        accelRating = accel;
        brakeRating = brake;
        dragRating = drag;
    }

    public void PopulateInfo()
    {
        this.Select();
        Debug.Log("button: " + gameObject.name);
        Debug.Log("targetCharacter: " + targetCharacter);
        
        if (targetCharacter.getAbility() != null)
        {
            Debug.Log("Ability Name: " + targetCharacter.getAbility().getAbilityName());
            Debug.Log("Ability Desc: " + targetCharacter.getAbility().getDescription());
            abilityNameBox.text = targetCharacter.getAbility().getAbilityName();
            abilityDescBox.text = targetCharacter.getAbility().getDescription();
            // abilityIconBox.sprite = targetCharacter.getAbility().getIcon();
        }
        else
        {
            abilityNameBox.text = "No ability";
            abilityDescBox.text = "No ability description";
            
        }
        // kart stats
        Kart kart = targetCharacter.getDefaultKart();
        kartStatsBox.text = targetCharacter.name + " | " + kart.name;
        speedRating.fillAmount = Mathf.Clamp01(kart._maxSpeed / 50f);
        accelRating.fillAmount = Mathf.Clamp01(kart._maxAcceleration / 20f);
        brakeRating.fillAmount = Mathf.Clamp01(kart._brakeStrength / 15f);
        dragRating.fillAmount = Mathf.Clamp01(kart._drag / 5f);
        
        foreach (Transform child in modelLocation.transform)
        {
            GameObject.Destroy(child.gameObject);
        }
        
        SpawnRacerModel(targetCharacter, targetCharacter.getDefaultKart(), modelLocation);

        RacerSelection racer = new RacerSelection();
        racer.character = targetCharacter;
        racer.kart = targetCharacter.getDefaultKart();
        
        UIController.SaveSelection(racer);
    }
    
    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(PopulateInfo);
    }
    
    private void SpawnRacerModel(Character character, Kart kart, GameObject spawnLocation)
    {
        // Initialize kart + character.
        GameObject kartObject = Instantiate(kart.kartPrefab, spawnLocation.transform);
        // ensures player cannot control the default playerinput
        Destroy(kartObject.GetComponent<PlayerInput>());
        
        
        kartObject.transform.position = spawnLocation.transform.position;
        
        // GameObject kartObject = Instantiate(kart.kartPrefab, spawnLocation.transform);
        // TODO - Gianluca: Had to change this to be 2 since one of the powerups messed up the order.
        // need a guaranteed way to get the characterslot object instead
        GameObject characterSlot = kartObject.transform.GetChild(2).transform.GetChild(0).gameObject; // First child should be the CharacterSlot!
        Debug.Log(characterSlot.gameObject.name);
        GameObject characterObject = Instantiate(character.characterPrefab, characterSlot.transform); 
        characterObject.transform.SetParent(characterSlot.transform, false);
        character.characterObject = characterObject;
        kart.kartObject = kartObject;
    }
    
}
