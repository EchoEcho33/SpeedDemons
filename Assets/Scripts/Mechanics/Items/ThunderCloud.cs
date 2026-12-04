using System;
using UnityEngine;
using Unity.Collections;
using System.Collections;

public class ThunderCloud : MonoBehaviour
{

    [Header("Thunder Cloud Attributes")]
    [ReadOnly] private float boltDelay = 3;
    
    // Position Variables
    [ReadOnly] private float heightAboveTrack = 4.5f;

    // Target Racer State to Apply Effects
    [ReadOnly] private RacerState targetRacerState;
    [ReadOnly] private Animator animator;
    

    void Awake()
    {
        // Set Cloud Above Track
        transform.position = new Vector3(transform.position.x, transform.position.y + heightAboveTrack, transform.position.z);
        //transform.Find("Model").TryGetComponent<Animator>(out animator);
        StartCoroutine(lightningBolt(boltDelay));
    }

    IEnumerator lightningBolt(float delay)
    {
        //animator.SetBool("CloudCharge", true);
        yield return new WaitForSeconds(delay);
        //animator.SetBool("Bolt", true);
        targetRacerState.ApplyDebuff(RacerState.Debuff.SPINOUT);
        yield return new WaitForSeconds(2);
        Destroy(this.gameObject);
    }
    /* ==== SETTERS ==== */

    public void SetTargetRacerState(RacerState racerState)
    {
        targetRacerState = racerState;
    }

    public void SetBoltDelay(float delay)
    {
        boltDelay = delay;
    }



}
