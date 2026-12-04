using System;
using System.Collections;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;

public class RaceUI : MonoBehaviour
{
    public PlayerController player;
    
    [Header("UI Elements")]
    [SerializeField]
    private Canvas _mainRaceCanvas;
    
    public Canvas MainRaceCanvas => _mainRaceCanvas;
    
    [SerializeField]
    private Image _primaryItemIcon;
    
    [SerializeField]
    private Image _secondaryItemIcon;

    [SerializeField]
    private Image _characterPortrait;

    [SerializeField] 
    private Image _racePositionRanking;
    
    private CancellationTokenSource _racePositionAnimToken;

    [SerializeField]
    private TMP_Text _playerLaps;
    [Header("Ability Gauge")]

    [SerializeField, Range(0, 360)]
    private int _minRotation;

    [SerializeField, Range(0,360)]
    private int _maxRotation;

    [SerializeField]
    private Image _dial;

    [Header("Countdown")]
    [SerializeField] private TextMeshProUGUI countdownText; 
    
    private int currCountdownValue;

    [SerializeField] public RectTransform viewport;

    public Camera playerCamera;

    public Event countdownFinished;

    [Header("UI Elements")]     
    [SerializeField]
    private SpriteAtlas racerRankingSprites;

    private void Start()
    {
        _primaryItemIcon.enabled = false;
        _secondaryItemIcon.enabled = false;
        _playerLaps.text = "1 / " + RaceManager.Instance.maxLaps;
        
        viewport.gameObject.SetActive(false);

        _dial.transform.rotation = Quaternion.Euler(0.0f, 0.0f, _minRotation);
        
        // need to delay ui init so that we can get camera rect from the PlayerInputManager's splitscreen
        // this can also be delayed by a certain amount of time if needed. right now it enables after the countdown is complete
        GameManager.Instance.UIManager.CountdownFinished += OnCountdownFinished;
    }

    private void OnCountdownFinished()
    {
        ApplyViewport();
    }
    
    // these player specific countdown functions are unused for now
    IEnumerator TickCountdown(int countdown)
    {
        
        currCountdownValue = countdown;
        while (currCountdownValue > 0)
        {
            countdownText.text = currCountdownValue.ToString();
            yield return new WaitForSeconds(1.0f);
            currCountdownValue--;
        }

        if (currCountdownValue <= 0)
        {
            // cant set active? doing this for now
            countdownText.enabled = false;
            
        }
    }

    public void TickTimer(int countdown)
    {
        currCountdownValue = countdown;
        if (currCountdownValue > 0)
        {
            countdownText.text = currCountdownValue.ToString();
            countdownText.enabled = true;
        }
        else
        {
            countdownText.enabled = false;
        }
    }

    public void UpdateLap(int currLap)
    {
        if (_playerLaps != null)
        {
            _playerLaps.text = currLap + " / " + RaceManager.Instance.maxLaps;
        } else
        {
            Debug.LogError("PlayerLaps text not set in UIManager.");
        }
    }

    public void PickUpItem(Item item)
    {
        if (!_primaryItemIcon.IsActive())
        {
            _primaryItemIcon.sprite = item.getIcon();
            _primaryItemIcon.enabled = true;
        } else if (!_secondaryItemIcon.IsActive())
        {
            _secondaryItemIcon.sprite = item.getIcon();
            _secondaryItemIcon.enabled = true;
        }
    }

    public bool UseItem()
    {
        if (_secondaryItemIcon.IsActive())
        {
            _primaryItemIcon.sprite = _secondaryItemIcon.sprite;
            _secondaryItemIcon.enabled = false;
            return true;
        } else if (_primaryItemIcon.IsActive())
        {
            _primaryItemIcon.enabled = false;
            _secondaryItemIcon.enabled = false;
            return true;
        }
        return false;
    }

    public void UpdateBar(int abilityBar, int abilityMaxValue)
    {
        float percentage = Math.Min(abilityBar / (float)abilityMaxValue, 1.0f);
        print("Diff: "+ (percentage * (_minRotation - _maxRotation)));
        print("Result: " + (_maxRotation - (percentage * (_minRotation - _maxRotation))));

        if (_dial != null)
        {
            _dial.transform.rotation = Quaternion.Euler(0.0f, 0.0f, _minRotation - (percentage * (_minRotation - _maxRotation)));
        } else
        {
            Debug.LogError("Dial not set in UIManager.");
        }
    }

    private void ApplyViewport()
    {
        if (playerCamera == null)
        {
            Debug.LogError("raceui cam assignment missing", this);
            return;
        }

        Rect cameraRect = playerCamera.rect;

        viewport.anchorMin = cameraRect.min;
        viewport.anchorMax = cameraRect.max;
        viewport.offsetMin = Vector2.zero;
        viewport.offsetMax = Vector2.zero;
        viewport.localScale = Vector3.one;
        viewport.gameObject.SetActive(true);
        UpdateRaceRankingSprite(player.RacerState.ranking);
    }

    public void UpdatePortrait(Sprite portrait)
    {
        _characterPortrait.sprite = portrait;
    }

    public void UpdateRaceRanking(int newRanking, bool isOvertake)
    {
        _racePositionAnimToken?.Cancel();
        _racePositionAnimToken?.Dispose();
        _racePositionAnimToken = new CancellationTokenSource();
        
        AnimateRaceRankingChange(newRanking, isOvertake, _racePositionAnimToken.Token);
    }

    private void UpdateRaceRankingSprite(int newRanking)
    {
        _racePositionRanking.sprite = racerRankingSprites.GetSprite($"SD_{newRanking}");
    }

    private async void AnimateRaceRankingChange(int newRanking, bool isOvertake, CancellationToken token)
    {
        Transform iconTransform = _racePositionRanking.transform;
        Vector3 startScale = Vector3.one * (isOvertake ? 1.35f : 0.65f);
        Vector3 endScale = iconTransform.localScale;
        
        float elapsedTime = 0.0f;
        float totalDuration = 0.65f;
        UpdateRaceRankingSprite(newRanking);
        while (elapsedTime < totalDuration)
        {
            await Awaitable.NextFrameAsync(token);
            elapsedTime += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsedTime / totalDuration);
            iconTransform.localScale = Vector3.Lerp(startScale, endScale, t * t);
        }
    }
}
