using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance {get; private set;}
    
    // Buffer of time between when voicelines can be called
    [SerializeField]
    private float _voicelineCooldown = 10.0f;

    private GameObject _dialogueBoxContainer;
    private Image _portrait;
    private TextMeshProUGUI _dialogueText;
    private TextMeshProUGUI _charName;
    private bool _onCooldown = false;

    public enum VoiceLineType
    {
        PASSING = 0,
        GETTINGPASSED = 1,
        HITTING = 2,
        GETTINGHIT = 3,
        ULT = 4,
        WINNING = 5
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        GlobalRaceUI UIManager = GameManager.Instance.UIManager;

        _dialogueBoxContainer = UIManager.DialogueContainer;
        _portrait = UIManager.CharPortrait;
        _dialogueText = UIManager.Dialogue;
        _charName = UIManager.CharName;
    }

    public void TriggerVoiceline(Character character, VoiceLineType voiceLineType)
    {
        if (!_onCooldown)
        {
            Character.CharacterVoices voices =  character.GetVoiceLines();
            string text = "";

            switch(voiceLineType)
            {
                case VoiceLineType.PASSING:
                    text = voices.passing.text;
                    break;

                case VoiceLineType.GETTINGPASSED:
                    text = voices.gettingPassed.text;
                    break;
                
                case VoiceLineType.HITTING:
                    text = voices.hitting.text;
                    break;
                
                case VoiceLineType.GETTINGHIT:
                    text = voices.gettingHit.text;
                    break;

                case VoiceLineType.ULT:
                    text = voices.ult.text;
                    break;

                case VoiceLineType.WINNING:
                    text = voices.winning.text;
                    break;
            }

            _dialogueText.text = text;
            _charName.text = character.GetCharacterType().ToString();
            _portrait.sprite = character.CharacterPortrait;
            _dialogueBoxContainer.SetActive(true);

            // Play voiceline logic and HIDE dialogue box a few seconds after the voiceline is over
            // For Sean to implement hehe
            if(character.voiceLineName != VoiceLineOrder.NightcrawlerVoice)
            {
                Debug.Log(((int)character.voiceLineName - 1) * 8 + ((int)voiceLineType - 1));
                AudioManager.instance.PlayOneShot(AudioEvents.instance.voiceLines[((int)character.voiceLineName) * 7 + ((int)voiceLineType)], transform.position);    
            }

            // TODO: Set the seconds to a few seconds longer than the voiceline
            StartCoroutine(DialogueBoxHide(5.0f));
        }
    }

    private IEnumerator DialogueBoxHide(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        _dialogueBoxContainer.SetActive(false);
        StartCoroutine(VoiceLineCooldown());
    }

    private IEnumerator VoiceLineCooldown()
    {
        _onCooldown = true;
        yield return new WaitForSeconds(_voicelineCooldown);
        _onCooldown = false;
    }
}
