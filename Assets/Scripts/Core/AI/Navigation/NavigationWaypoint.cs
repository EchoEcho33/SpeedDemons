using System;
using UnityEngine;

[Serializable]
public class NavigationWaypoint : ScriptableObject
{
    public int racingLineID;

    public int checkpointID;
    
    private NavigationWaypoint[] next;
    
    public NavigationWaypoint[] Next { get => next ; set => next = value; }

    public Vector3 position;
    
    public void SetNext(NavigationWaypoint[] nextWaypoints)
    {
        next = nextWaypoints; 
    }

    public void SetNext(NavigationWaypoint nextWaypoints)
    {
        next = new[] { nextWaypoints }; 
    }
    
    public void AddNext(NavigationWaypoint nextWaypoint)
    {
        if (next == null)
        {
            SetNext(nextWaypoint);
            return;
        }

        NavigationWaypoint[] newNext = new NavigationWaypoint[next.Length + 1];
        next.CopyTo(newNext, 0);
        newNext[^1] = nextWaypoint;
        next = newNext;
    }
}
