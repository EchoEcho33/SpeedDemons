using FMODUnity;
using UnityEngine;

public class MainMenuAudio : MonoBehaviour
{
    public StudioEventEmitter backgroundMusic;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        backgroundMusic = AudioManager.instance.createEmitter(AudioEvents.instance.characterSelectMusic, this.gameObject);
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
