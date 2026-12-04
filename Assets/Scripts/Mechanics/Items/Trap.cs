//using System.Threading.Tasks.Dataflow;
using System;
using UnityEngine;
using Debug = UnityEngine.Debug;

public abstract class Trap : MonoBehaviour
{
    [Header("Trap Attributes")]
    [SerializeField] private float _gravity = 9.8f;
    [SerializeField] private float heightAboveTrack = 0.5f;

    private bool grounded = false;

    public virtual void Update()
    {
        if (!grounded) {gravity();}
        
    }

    private void gravity()
    {   
        Debug.DrawRay(transform.position, -transform.up * heightAboveTrack, Color.red, 1);
        transform.position = new Vector3 (transform.position.x, transform.position.y - _gravity * Time.deltaTime, transform.position.z);
        if (Physics.Raycast(transform.position, -transform.up, out RaycastHit hit, heightAboveTrack, 1 << LayerMask.NameToLayer("GroundLayer")))
        {
            grounded = true;
        }
    }
}
