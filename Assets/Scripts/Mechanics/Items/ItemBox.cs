using System;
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
            Drive controller = other.gameObject.GetComponent<Drive>();

            Debug.Log(controller.Racer.RacerState.ranking);
            Item randomItem = GameManager.Instance.GetRandomItem(controller.Racer.RacerState.ranking);

            controller.Racer.RacerState.PickUpItem(randomItem);

            if (other.gameObject.CompareTag("Player"))
            {
                AudioManager.instance.PlayOneShot(AudioEvents.instance.hitItemBoxPlayer, this.transform.position);
            } else
            {
                AudioManager.instance.PlayOneShot(AudioEvents.instance.hitItemBoxAI, this.transform.position);
            }

            RaceManager.Instance.RespawnSelf(gameObject);
            gameObject.SetActive(false);
        } 
    }
}
