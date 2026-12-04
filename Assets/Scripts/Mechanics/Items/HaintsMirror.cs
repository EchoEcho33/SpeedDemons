using UnityEngine;
using System.Collections.Generic;

public class HaintsMirror : Item
{

    [Header("Haint's Mirror Attributes")]
    // Max Duration Lamp will Remain
    [SerializeField] private float duration = 10;
    [SerializeField]
    private GameObject _curseVFX;

    public override void Use(RacerState racer)
    {
        // Get List of All Racers
        List<GameObject> racerList = new List<GameObject>();

        racerList.AddRange(GameObject.FindGameObjectsWithTag("Player"));
        racerList.AddRange(GameObject.FindGameObjectsWithTag("AI"));

        foreach (GameObject player in racerList)
        {
            // Attempt to Find Each Player's Drive Code to Access RacerState
            if (player.TryGetComponent<Drive>(out var drive))
            {
                RacerState targetRacerState = drive.Racer.RacerState;

                if (targetRacerState == null)
                {
                    Debug.Log("ERROR: Could Not Find RacerState for " + player.name);
                    continue;
                }

                if (targetRacerState.Equals(racer)) { continue; }
                
                if (targetRacerState.ApplyDebuff(RacerState.Debuff.MIRRORED, duration, 0))
                {
                    targetRacerState.ApplyVFX(_curseVFX, duration);
                } // Multiplier Does Not Matter
            }
        }
    }
}

