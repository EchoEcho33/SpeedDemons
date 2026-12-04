using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ItemBox : MonoBehaviour
{

    // When a player enters the collider, picks up the item and adds it to the UI
    // When an AI enters the collider, TODO 
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player") || other.gameObject.CompareTag("AI"))
        {
            // Attempt To Get Racer State to get Item based on Ranking
            other.TryGetComponent<Drive>(out var drive);
            RacerState targetRacerState = drive.Racer.RacerState;

            Item randomItem = GameManager.Instance.GetRandomItem(targetRacerState.ranking);
            
            if (other.gameObject.CompareTag("Player"))
            {
                AudioManager.instance.PlayOneShot(AudioEvents.instance.hitItemBoxPlayer, this.transform.position);
            } else
            {
                AudioManager.instance.PlayOneShot(AudioEvents.instance.hitItemBoxAI, this.transform.position);
            }

            Drive controller = other.gameObject.GetComponent<Drive>();
            controller.Racer.RacerState.PickUpItem(randomItem);
            
            RaceManager.Instance.RespawnSelf(gameObject);
            gameObject.SetActive(false);
        } 
    }
}
