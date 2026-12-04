using UnityEngine;
using System.Collections.Generic;

public class ThunderbirdFeather : Item
{

    [Header("Thunderbird Feather Attributes")]
    [SerializeField] private float boltDelay = 10;
    [SerializeField] private GameObject thundercloudPrefab;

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

                // Do Not Apply Cloud to Users Not in First Place
                if (targetRacerState.ranking != 1) { continue; }

                // Do Not Apply Cloud to User 
                if (targetRacerState.Equals(racer)) { continue; }

                // Creates Lamp Object Slightly in front of Player
                GameObject cloud = Instantiate(thundercloudPrefab, player.transform.position, player.transform.rotation);

                // Get ThunderCloud Script from Created Instance
                ThunderCloud thundercloud = cloud.GetComponent<ThunderCloud>();

                // Set ThunderCloud Attributes
                thundercloud.SetBoltDelay(boltDelay);
                thundercloud.SetTargetRacerState(targetRacerState);

                // Set Thunder Cloud to Child of Racer to Follow
                thundercloud.transform.SetParent(player.transform);

            }
        }
    }



}
