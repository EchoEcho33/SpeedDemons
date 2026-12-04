using UnityEngine;
using System.Collections.Generic;

public class Lamp : Item
{

    [Header("Lamp Attributes")]
    // Max Duration Lamp will Remain
    [SerializeField] private float duration = 10;
    // Maximum Turn Angle (in degrees) Lamp will Force
    [SerializeField] private float maxAngleOfDeviance = 0;
    // Determines How Long the Lamp will Stay at Maximum Deviance (Higher = Longer)
    [SerializeField] private float delayScaling = 3;
    [SerializeField] private GameObject lampPrefab;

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

                // Do Not Apply Lamp to User 
                if (targetRacerState.Equals(racer)) { continue; }

                if (targetRacerState.RabbitFootCheck()) { continue; }

                // Creates Lamp Object Slightly in front of Player
                GameObject lamp = Instantiate(lampPrefab, player.transform.position + 3 * player.transform.forward, player.transform.rotation);

                // Get LampObject Script from Created Instance
                LampObject lampObject = lamp.GetComponent<LampObject>();

                // Set Lamp Attributes
                lampObject.SetMaxAngleOfDeviance(maxAngleOfDeviance);
                lampObject.SetMaxDuration(duration);
                lampObject.SetDelayScaling(delayScaling);
                lampObject.SetTargetRacerState(targetRacerState);

                // Set Lamp to Child of Racer to Follow
                lampObject.transform.SetParent(player.transform);

            }
        }
    }
}
