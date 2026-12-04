using Unity.VisualScripting;
using UnityEngine;

public abstract class Ability : MonoBehaviour
{
    public abstract void TriggerAbility(RacerState state);

    [Header("Ability Info")]
    [SerializeField] protected string abilityName;
    [SerializeField] protected string description;
    [SerializeField] protected Sprite icon;
    
    public string AbilityName => abilityName;
    
    public string Description => description;
    public Sprite Icon => icon;

    // this is bad inheritance, but because we don't attach the ability prefabs to the players, we need this for the charselect
    // - gianluca
    public abstract string getAbilityName();

    public abstract string getDescription();

    // no icons rn
    //public abstract Sprite getIcon();
}
