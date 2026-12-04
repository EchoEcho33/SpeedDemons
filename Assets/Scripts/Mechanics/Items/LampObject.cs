using System;
using UnityEngine;
using Unity.Collections;

public class LampObject : MonoBehaviour
{

    [Header("Lamp Object Attributes")]
    [ReadOnly] private float maxDuration = 10;
    [ReadOnly] private float maxAngleOfDeviance = 25;
    [ReadOnly] private float delayScaling = 3;
    
    // Timer Variables
    [ReadOnly] private float duration = 0;
    [ReadOnly] private float angleOfDeviance = 0;

    // Position Variables
    [ReadOnly] private float heightAboveTrack = 4f;
    [ReadOnly] private float dir = 0;

    // Target Racer State to Apply Effects
    [ReadOnly] private RacerState targetRacerState;

    void Awake()
    {
        // Set Lamp Above Track
        transform.position = new Vector3(transform.position.x, transform.position.y + heightAboveTrack, transform.position.z);

        // Set Random Initial Direction for Lamp
        dir = UnityEngine.Random.Range(0, 1) == 0 ? -1 : 1;
    }
    void Update()
    {
        // Duration Timer
        duration += Time.deltaTime;

        if (duration >= maxDuration) { Destroy(this.gameObject); }

        // Set Angle of Deviance
        angleOfDeviance = Math.Clamp(maxAngleOfDeviance * (float) Math.Sin(dir * duration * Math.PI / delayScaling), -maxAngleOfDeviance, maxAngleOfDeviance);

        // Force Turn in Direction
        targetRacerState.RacerController.Drive.Turn(angleOfDeviance / 90);

        // Update Lamp Rotation (Scaled to Rotate to 45 degrees)
        transform.localRotation = Quaternion.Euler(0, 0, angleOfDeviance * 45 / maxAngleOfDeviance); 
    }

    /* ==== SETTERS ==== */
    public void SetMaxAngleOfDeviance(float angle)
    {
        maxAngleOfDeviance = angle;
    }

    public void SetTargetRacerState(RacerState racerState)
    {
        targetRacerState = racerState;
    }

    public void SetMaxDuration(float dur)
    {
        maxDuration = dur;
    }

    public void SetDelayScaling(float delay)
    {
        delayScaling = delay;
    }



}
