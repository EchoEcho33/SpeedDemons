using System;
using UnityEngine;

public enum ECharacterType
{
    None,
    Mothman,
    Nessie,
    Yeti,
    Jackalope,
    Nightcrawler
}

public enum VoiceLineOrder
{
    NessieVoice = 0,
    YetiVoice = 1,
    JackalopeVoice = 2,
    MothmanVoice = 3,
    NightcrawlerVoice = 4
}

[CreateAssetMenu(fileName = "Character", menuName = "Scriptable Objects/Character")]
public class Character : ScriptableObject
{
    [SerializeField]
    private ECharacterType characterType = ECharacterType.None;
    
    [SerializeField]
    private Kart defaultKart;

    [SerializeField]
    public Ability ability;

    [SerializeField]
    public GameObject characterPrefab;

    [SerializeField]
    public Sprite PolaroidBG;

    [SerializeField]
    public Sprite CharacterPortrait;
    
    [HideInInspector]
    public GameObject characterObject;
    
    public readonly int _spawnVerticalDisplacement = 2;

    [SerializeField]
    public int abilityCharge = 20;

    [SerializeField]
    public VoiceLineOrder voiceLineName;


    [Serializable]
    public struct VoiceLine
    {
        [SerializeField]
        public string text;
        [SerializeField]
        public AudioClip audioFile;
    }

    [Serializable]
    public struct CharacterVoices
    {
        [SerializeField]
        public VoiceLine passing;
        [SerializeField]
        public VoiceLine gettingPassed;
        [SerializeField]
        public VoiceLine hitting;
        [SerializeField]
        public VoiceLine gettingHit;
        [SerializeField]
        public VoiceLine ult;
        [SerializeField]
        public VoiceLine winning;
    }

    [SerializeField]
    private CharacterVoices VoiceLines;

    public ECharacterType GetCharacterType()
    {
        return characterType;
    }

    public void TriggerAbility(RacerState state)
    {
        DialogueManager.Instance.TriggerVoiceline(this, DialogueManager.VoiceLineType.ULT);
        ability.TriggerAbility(state);
    }
    
    // Some getters necessary for the character selection UI.
    public Kart getDefaultKart()
    {
        return defaultKart;
    }
    
    public Ability getAbility()
    {
        return ability;
    }

    public CharacterVoices GetVoiceLines()
    {
        return VoiceLines;
    }
}
