using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class NearDetector : MonoBehaviour
{
    private List<RacerState> racers = new List<RacerState>();

    public List<RacerState> Detect(float radius)
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, radius);
        print(hits.Count());

        foreach (Collider hit in hits)
        {
            Drive drive = hit.GetComponent<Drive>();

            if (drive == null)
                continue;

            racers.Add(drive.Racer.RacerState);
        }

        print(racers.Count());

        return racers;
    }
}
