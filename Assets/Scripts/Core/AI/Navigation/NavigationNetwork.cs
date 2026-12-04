using System;
using System.Collections.Generic;
using System.IO;
using JetBrains.Annotations;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

[ExecuteInEditMode]
public class NavigationNetwork : MonoBehaviour
{
    // used for saving and loading waypoint data from navNetworkJSON
    [Serializable]
    public class NavigationNetworkData
    {
        public List<RacingLineData> racingLines;

        public NavigationNetworkData(List<RacingLineData> racingLines)
        {
            this.racingLines = racingLines;
        }
    }
    
    [Serializable]
    public class RacingLineData
    {
        public List<NavigationWaypointData> waypoints;

        public RacingLineData(List<NavigationWaypointData> waypoints)
        {
            this.waypoints = waypoints;
        }
    }

    public class RacingLine
    {
        public NavigationWaypoint head;

        public List<NavigationWaypoint> waypoints = new();
        
        public List<NavigationWaypoint> checkpointWaypoints = new();
    }

    public NavigationWaypoint head
    {
        get
        {
            if (racingLines == null || racingLines?.Count == 0)
                return null;

            int index = UnityEngine.Random.Range(0, racingLines.Count);
            return racingLines[index].head;
        }  
    }
    
    public List<RacingLine> racingLines { get ; private set ;}
    
    private List<NavigationWaypoint> checkpointWaypoints = new();

#if UNITY_EDITOR
    private List<NavigationWaypoint> networkWaypoints = new();  // used for tracking all waypoints for editor
    
    private Color[] racingLineColors =
    {
        new (0f, .5f, 1f, .5f),
        new (0f, .5f, .5f, .5f)
    };
#endif

    [SerializeField] 
    private List<TextAsset> raceTelemetryJSONRecordings;

    [SerializeField] 
    private TextAsset navNetworkJSON;
    
    [SerializeField, Range(0f, 90f), Tooltip("Largest turn, in degrees, a racer has to make to switch onto another racing line.")]
    private float maxLinkAngle = 25f;

    [SerializeField, Min(0f), Tooltip("Longest a link between racing lines can be.")]
    private float maxLinkDistance = 30f;
    
    private const float MinSqrDistance = 0.0001f;
    
    /** Callback for when a navigation network is generated. */
    public event Action OnNetworkGenerated;
    
    public void Start()
    {
        ClearNetwork();
        GenerateNetwork();
    }
    
    // TODO: Change this to be more than just a network from a recording from telemetry :D
    private void GenerateNetwork()
    {
        racingLines = new List<RacingLine>();
        
        if (navNetworkJSON != null)
        {
            GenerateNetworkFromNavNetworkJSON();
        } 
        else if (raceTelemetryJSONRecordings != null)
        {
            GenerateNetworkFromTelemetryJSON();
        }
    }

    private void GenerateNetworkFromNavNetworkJSON() 
    {
        NavigationNetworkData navNet = JsonUtility.FromJson<NavigationNetworkData>(navNetworkJSON.text);

        int count = 0;
        foreach (RacingLineData lineData in navNet.racingLines)
        { 
            GenerateRacingLineFromData(lineData, count++);
        }
        
        LinkRacingLines();
    }
    
    private void GenerateRacingLineFromData(RacingLineData data, int id)
    {
        RacingLine racingLine = new();
        NavigationWaypoint curr = CreateWaypoint(data.waypoints[0].Position, id, data.waypoints[0].CheckpointID);
        racingLine.head = curr;
        racingLine.waypoints.Add(curr);

        int checkpointCounter = 0;
        List<NavigationWaypoint> markedWaypoints = new List<NavigationWaypoint> { curr };

        for (int i = 1; i < data.waypoints.Count; i++)
        {
            NavigationWaypointData waypointData = data.waypoints[i];
            NavigationWaypoint next = CreateWaypoint(waypointData.Position, id, waypointData.CheckpointID);
            curr.SetNext(next);
            curr = next;
            racingLine.waypoints.Add(curr);

            if (checkpointCounter != waypointData.CheckpointID)
            {
                checkpointCounter++;
                markedWaypoints.Add(curr);
            }
        }

        curr.SetNext(racingLine.head);

        for (int i = 0; i < markedWaypoints.Count; i++)
        {
            NavigationWaypoint startFinishLineWaypoint = CreateCheckpointWaypoint(i, markedWaypoints[i].Next);
            if (startFinishLineWaypoint != null) racingLine.checkpointWaypoints.Add(startFinishLineWaypoint);
        }
        
        racingLines.Add(racingLine);
    }

    private void GenerateNetworkFromTelemetryJSON()
    {
        int count = 0;
        foreach (TextAsset recordingAsset in raceTelemetryJSONRecordings)
        {
            RacerTelemetryRecording recording = JsonUtility.FromJson<RacerTelemetryRecording>(recordingAsset.text);
            GenerateRacingLineFromRecording(recording, count++);
        }

        LinkRacingLines();
        
        OnNetworkGenerated?.Invoke();
        Debug.LogError("Navigation Network Generated. AI Initialized.");
    }

    private void GenerateRacingLineFromRecording(RacerTelemetryRecording recording, int id)
    {
        RacingLine racingLine = new();
        NavigationWaypoint curr = CreateWaypoint(recording.frames[0].RacerPosition, id, recording.frames[0].CheckpointID);
        racingLine.head = curr;
        racingLine.waypoints.Add(curr);

        int checkpointCounter = 0;
        List<NavigationWaypoint> markedWaypoints = new List<NavigationWaypoint> { curr };

        for (int i = 1; i < recording.frames.Count; i++)
        {
            RacerTelemetryFrame frame = recording.frames[i];
            NavigationWaypoint next = CreateWaypoint(frame.RacerPosition, id, frame.CheckpointID);
            curr.SetNext(next);
            curr = next;
            racingLine.waypoints.Add(curr);

            if (checkpointCounter != frame.CheckpointID)
            {
                checkpointCounter++;
                markedWaypoints.Add(curr);
            }
        }

        curr.SetNext(racingLine.head);

        for (int i = 0; i < markedWaypoints.Count; i++)
        {
            NavigationWaypoint startFinishLineWaypoint = CreateCheckpointWaypoint(i, markedWaypoints[i].Next);
            if (startFinishLineWaypoint != null) racingLine.checkpointWaypoints.Add(startFinishLineWaypoint);
        }
        
        racingLines.Add(racingLine);
    }

    private NavigationWaypoint CreateWaypoint(Vector3 position, int racingLineID, int checkpointID)
    {
        NavigationWaypoint waypoint = ScriptableObject.CreateInstance<NavigationWaypoint>();
        waypoint.position = position;
        waypoint.racingLineID = racingLineID;
        waypoint.checkpointID = checkpointID;

#if UNITY_EDITOR
        networkWaypoints.Add(waypoint);
#endif
        return waypoint;
    }

    // TODO: Clean this up later v
    private void LinkRacingLines()
    {
        foreach (RacingLine racingLine in racingLines)
        {
            for (int i = 0; i < racingLine.waypoints.Count; i++)
            {
                NavigationWaypoint waypoint = racingLine.waypoints[i];
                Vector3? forward = GetForward(racingLine, i);
                if (forward == null) continue;

                foreach (RacingLine otherLine in racingLines)
                {
                    if (otherLine == racingLine) continue;

                    int anchorIndex = FindNearestIndex(waypoint, otherLine);
                    if (anchorIndex < 0) continue;

                    NavigationWaypoint target = FindTarget(waypoint, forward.Value, otherLine, anchorIndex, maxLinkAngle, maxLinkDistance * maxLinkDistance);
                    if (target != null) waypoint.AddNext(target);
                }
            }
        }
    }
    
    private Vector3? GetForward(RacingLine line, int index)
    {
        Vector3 position = line.waypoints[index].position;
        for (int step = 1; step < line.waypoints.Count; step++)
        {
            Vector3 forward = line.waypoints[(index + step) % line.waypoints.Count].position - position;
            if (forward.sqrMagnitude > MinSqrDistance) return forward;
        }

        return null;
    }
    
    private static int FindNearestIndex(NavigationWaypoint waypoint, RacingLine otherLine)
    {
        int nearestIndex = -1;
        float nearestSqrDistance = float.MaxValue;

        for (int i = 0; i < otherLine.waypoints.Count; i++)
        {
            NavigationWaypoint candidate = otherLine.waypoints[i];
            if (candidate.checkpointID != waypoint.checkpointID) continue;

            float sqrDistance = (candidate.position - waypoint.position).sqrMagnitude;
            if (sqrDistance >= nearestSqrDistance) continue;

            nearestIndex = i;
            nearestSqrDistance = sqrDistance;
        }

        return nearestIndex;
    }

    private static NavigationWaypoint FindTarget(NavigationWaypoint waypoint, Vector3 forward, RacingLine otherLine, int anchorIndex, float maxLinkAngle, float sqrMaxLinkDistance)
    {
        for (int step = 1; step < otherLine.waypoints.Count; step++)
        {
            NavigationWaypoint candidate = otherLine.waypoints[(anchorIndex + step) % otherLine.waypoints.Count];
            Vector3 toCandidate = candidate.position - waypoint.position;

            float sqrDistance = toCandidate.sqrMagnitude;
            if (sqrDistance > sqrMaxLinkDistance) return null;
            if (sqrDistance <= MinSqrDistance) continue;

            if (Vector3.Angle(forward, toCandidate) <= maxLinkAngle) return candidate;
        }

        return null;
    }
    // TODO: Clean this up later ^
    
    private NavigationWaypoint CreateCheckpointWaypoint(int checkpointID, NavigationWaypoint[] nextWaypoints)
    {
        if (nextWaypoints == null) return null;
        if (RaceManager.Instance == null) return null;
        
        NavigationWaypoint waypoint = ScriptableObject.CreateInstance<NavigationWaypoint>();
        TrackCheckpoint checkpoint = RaceManager.Instance.GetCheckpoint(checkpointID);
        if (checkpoint == null) return null;
        
        waypoint.position = checkpoint.GetPosition();
        waypoint.SetNext(nextWaypoints);
        return waypoint;
    }
    
    public NavigationWaypoint GetCheckpointWaypoint(int checkpointID)
    {
        if (checkpointID < 0 || checkpointWaypoints.Count <= checkpointID) return null;
        
        return checkpointWaypoints[checkpointID];
    }

    private void ClearNetwork()
    {
        if (racingLines != null)
        {
            foreach (RacingLine racingLine in racingLines)
            {
                if (racingLine.head == null) continue;

                HashSet<NavigationWaypoint> visited = new();
                ClearNetworkHelper(racingLine.head, visited);
            
                foreach (NavigationWaypoint waypoint in racingLine.checkpointWaypoints)
                {
                    if (waypoint == null) continue;

                    if (Application.isPlaying)
                    {
                        Destroy(waypoint);
                    }
                    else
                    {
                        DestroyImmediate(waypoint);
                    }
                }
            }
        }

#if UNITY_EDITOR
        networkWaypoints.Clear();
#endif
        
        checkpointWaypoints.Clear();
        racingLines?.Clear();
    }

    private void ClearNetworkHelper(NavigationWaypoint curr, HashSet<NavigationWaypoint> visited)
    {
        if (curr == null || !visited.Add(curr)) return;

        if (curr.Next != null)
        {
            foreach (NavigationWaypoint nextWaypoint in curr.Next)
            {
                ClearNetworkHelper(nextWaypoint, visited);
            }
        }

        if (Application.isPlaying)
        {
            Destroy(curr);
        }
        else
        {
            DestroyImmediate(curr);
        }
    }
    
#if UNITY_EDITOR
    [ContextMenu("Regenerate Network")]
    private void RegenerateNetwork()
    {
        ClearNetwork();
        GenerateNetwork();
    }

    private void OnValidate()
    {
        if (raceTelemetryJSONRecordings == null)
        {
            ClearNetwork();
        }
    }

    private void OnEnable()
    {
        if (Application.isPlaying) return;
        ClearNetwork();
        GenerateNetwork();
    }

    private void OnDisable()
    {
        ClearNetwork();
    }
    
    private void OnDrawGizmos()
    {
        if (Application.isPlaying || head == null) return;

        int count = 0;
        foreach (RacingLine racingLine in racingLines)
        {
            Gizmos.color = racingLineColors[count++];

            foreach (NavigationWaypoint waypoint in racingLine.waypoints)
            {
                Gizmos.DrawSphere(waypoint.position, 1f);
                if (waypoint.Next?[0] != null) Gizmos.DrawLine(waypoint.position, waypoint.Next[0].position);
            }
            
            foreach (NavigationWaypoint waypoint in racingLine.checkpointWaypoints)
            {
                Gizmos.DrawSphere(waypoint.position, 1f);
            
                if (waypoint.Next == null) continue;
                foreach (NavigationWaypoint nextWaypoint in waypoint.Next)
                {
                    Gizmos.DrawLine(waypoint.position, nextWaypoint.position);
                }
            }
        }

        count = 0;
        foreach (RacingLine line in racingLines)
        {
            Gizmos.color = racingLineColors[count++];
            foreach (NavigationWaypoint waypoint in line.waypoints)
            {
                if (waypoint.Next == null) continue;

                for (int i = 1; i < waypoint.Next.Length; i++)
                {
                    if (waypoint.Next[i] != null) Gizmos.DrawLine(waypoint.position, waypoint.Next[i].position);
                }
            }
        }
    }

    public List<NavigationWaypoint> GetNetworkWaypoints()
    {
        return networkWaypoints;
    }

    [ContextMenu("Save Changes to Nav Network JSON")]
    public void SaveNetworkChanges()
    {
        if (head == null) return;
        
        List<RacingLineData> racingLineData = new();
        foreach (RacingLine racingLine in racingLines)
        {
            List<NavigationWaypointData> waypoints = new();
            List<NavigationWaypoint> afterCheckPointWaypoints = new();
            
            foreach (NavigationWaypoint checkpoint in racingLine.checkpointWaypoints)
            {
                if (checkpoint.Next != null)
                {
                    foreach (var waypoint in checkpoint.Next)
                    {
                        afterCheckPointWaypoints.Add(waypoint);
                    }
                }
            }

            PopulateWaypointData(afterCheckPointWaypoints, waypoints, racingLine.head, racingLine.head, racingLine.checkpointWaypoints, 0);
            
            RacingLineData lineData = new RacingLineData(waypoints);
            racingLineData.Add(lineData);
        }

        string relativePath;
        if (navNetworkJSON != null)
        {
            relativePath = AssetDatabase.GetAssetPath(navNetworkJSON).Remove(0, 7); // remove /Assets/
        } 
        else
        {
            relativePath = $"{SceneManager.GetActiveScene().name}_NavNetwork_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.json";
        }

        string path = Path.Combine(Application.dataPath, relativePath); // save it to current nav network JSON path 
        try
        {
            NavigationNetworkData navNetworkData = new NavigationNetworkData(racingLineData);
            
            string json = JsonUtility.ToJson(navNetworkData);
            File.WriteAllText(path, json);
            AssetDatabase.ImportAsset("Assets/" + relativePath);
            AssetDatabase.Refresh();
            navNetworkJSON = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/" + relativePath);

            Debug.Log($"Navigation network saved to: {path}");
        }
        catch (Exception e)
        {
            Debug.LogError(e);
        }
    }

    private void PopulateWaypointData(List<NavigationWaypoint> afterCheckPointWaypoints, List<NavigationWaypointData> waypoints, NavigationWaypoint curr, NavigationWaypoint lineHead, List<NavigationWaypoint> checkpointsWaypoints, int currCheckpoint)
    {
        if (curr == null) return;

        if (!checkpointsWaypoints.Contains(curr)) 
        {
            if (curr != head && curr.Next != null && curr.Next[0] != null)
            {
                if (afterCheckPointWaypoints.Contains(curr.Next[0]))
                {
                    currCheckpoint++;

                }
            }

            var data = new NavigationWaypointData(curr.position, currCheckpoint);   // need to get checkpoint ID from somewhere
            waypoints.Add(data);
        }

        if (curr.Next == null) return;

        foreach (NavigationWaypoint next in curr.Next)
        {
            if (next == null) continue;
            if (next == lineHead) continue;

            PopulateWaypointData(afterCheckPointWaypoints, waypoints, next, lineHead, checkpointsWaypoints, currCheckpoint);
        }
    }
#endif
}
