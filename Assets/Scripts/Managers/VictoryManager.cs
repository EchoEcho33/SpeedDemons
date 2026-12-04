using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class VictoryManager : MonoBehaviour
{
    [SerializeField]
    public List<Vector3> podiumPositions = new List<Vector3>();

    public void Start()
    {
        InitializePodium(GameManager.Instance.finishedRacerStates);
    }

    public void InitializePodium(List<RacerState> racerStates)
    {
        for (int i = 0; i < 3; i++)
        {
            if (racerStates[i] == null) break;
            GameObject podiumPos = new GameObject();
            podiumPos.transform.position = racerStates[i].transform.position;
            SpawnRacerModel(racerStates[i].selectedCharacter, racerStates[i].selectedKart, podiumPos);
        }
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