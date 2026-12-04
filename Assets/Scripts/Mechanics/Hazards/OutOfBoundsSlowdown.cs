using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.ProBuilder.Shapes;

[RequireComponent(typeof(Collider))]
public class OutOfBoundsSlowdown : MonoBehaviour
{
    private Collider collide;
    private bool inCollider;

    private void OnDrawGizmos()
    {
        if (collide == null)
            collide = gameObject.GetComponent<SphereCollider>();
        
        if (collide is SphereCollider)
        {
            SphereCollider sphere = collide as SphereCollider;
            Gizmos.color = Color.azure;
            Gizmos.DrawWireSphere(gameObject.transform.position, sphere.radius);
        }

    }

    public void OnTriggerEnter(Collider other)
    {
        Drive collisionRacer = other.gameObject.GetComponent<Drive>();

        if (collisionRacer != null)
        {
            if (!collisionRacer.Racer.SpinOut)
            {
                collisionRacer.Racer.RacerState.GrassSlowdown(0.75f);
            }
            
        }
    }

    public void OnTriggerExit(Collider other)
    {
        Drive collisionRacer = other.gameObject.GetComponent<Drive>();

        if (collisionRacer != null)
        {
            if (!collisionRacer.Racer.SpinOut)
            {
                collisionRacer.Racer.RacerState.RemoveSpeedDebuff();
            }
            
        }
    }

}
