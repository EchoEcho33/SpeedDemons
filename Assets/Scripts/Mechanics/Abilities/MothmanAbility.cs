using System;
using System.Collections.Generic;
using UnityEngine;

public class MothmanAbility : Ability
{
    
    [Header("Moth Spawning")]
    [SerializeField]
    private GameObject _moth;
    [SerializeField]
    private GameObject _nearDetector;
    // How close enemies must be to be targeted upon activation
    [SerializeField, Min(0.1f)]
    private float _spawnDistanceThreshold = 100.0f;
    // How close the moth needs to get to apply debuff
    [SerializeField, Min(0.1f)]
    private float _mothDistanceThreshold = 3.0f;
    [SerializeField, Min(0.1f)]
    private float _mothSpeed = 2.5f;

    [Header("Debuff")]
    [SerializeField, Min(1)]
    private int _abilityPointReduction = 3;
    [SerializeField, Range(0.1f, 0.9f)]
    private float _speedReduction = 0.8f;
    [SerializeField, Min(1)]
    private float _debuffDuration = 2.0f;

    public override void TriggerAbility(RacerState state)
    {
        GameObject nearDetector = Instantiate(_nearDetector, state.RacerController.Drive.gameObject.transform.position, Quaternion.identity);
        nearDetector.GetComponent<SphereCollider>().radius = _spawnDistanceThreshold;

        List<RacerState> racerStates = nearDetector.GetComponent<NearDetector>().Detect(_spawnDistanceThreshold);
        Destroy(nearDetector);

        foreach (RacerState racerState in racerStates)
        {
            GameObject moth = Instantiate(_moth, state.RacerController.Drive.gameObject.transform.position, Quaternion.identity);
            MothmanChild child = moth.GetComponent<MothmanChild>();
            child.Instantiate(racerState, _mothDistanceThreshold, _mothSpeed, _debuffDuration, _speedReduction, _abilityPointReduction);
        }

        return;
    }
    
    public override string getAbilityName()
    {
        return "Go, My Children!"; 
    }

    public override string getDescription()
    {
        return "Summon a mini mothman that reduces other racer's speeds and drains their ability bar!";
    }
}
