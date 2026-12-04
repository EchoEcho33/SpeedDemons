using UnityEngine;

public class MothmanAbility : Ability
{
    [Header("Moth Spawning")]
    [SerializeField]
    private GameObject _moth;
    // How close enemies must be to be targeted upon activation
    [SerializeField, Min(0.1f)]
    private float _spawnDistanceThreshold = 10.0f;
    // How close the moth needs to get to apply debuff
    [SerializeField, Min(0.1f)]
    private float _mothDistanceThreshold = 1.0f;
    [SerializeField, Min(0.1f)]
    private float _mothSpeed = 2.0f;

    [Header("Debuff")]
    [SerializeField, Min(1)]
    private int _abilityPointReduction = 3;
    [SerializeField, Range(0.1f, 0.9f)]
    private float _speedReduction = 0.8f;
    [SerializeField, Min(1)]
    private float _debuffDuration = 2.0f;

    public override void TriggerAbility(RacerState state)
    {
        return;
    }
}
