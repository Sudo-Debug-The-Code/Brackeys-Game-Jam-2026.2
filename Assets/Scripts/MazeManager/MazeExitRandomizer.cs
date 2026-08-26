using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Randomly selects one logical maze exit.
/// Each logical exit can exist on multiple maze layers.
/// All physical exit points with the selected Exit ID are opened.
/// </summary>
public class MazeExitRandomizer : MonoBehaviour
{
    [SerializeField] private MazeExitPoint[] exitPoints;

    // The selected logical exit ID.
    public int CurrentExitID { get; private set; }

    // Kept for compatibility with existing code.
    public int CurrentExitIndex { get; private set; }

    // All physical exit points found in the scene.
    public MazeExitPoint[] ExitPoints => exitPoints;

    private void Awake()
    {
        GameObject[] exitObjects = GameObject.FindGameObjectsWithTag("Exit");

        exitPoints = new MazeExitPoint[exitObjects.Length];

        for (int i = 0; i < exitObjects.Length; i++)
        {
            exitPoints[i] = exitObjects[i].GetComponent<MazeExitPoint>();
        }
    }

    /// <summary>
    /// Randomly selects one logical exit ID and opens every
    /// physical exit with that ID.
    /// </summary>
    public void RandomizeExit()
    {
        if (exitPoints == null || exitPoints.Length == 0)
        {
            Debug.LogError("MazeExitRandomizer: No exit points found.");
            return;
        }

        // Collect unique logical exit IDs.
        HashSet<int> exitIDs = new HashSet<int>();

        foreach (MazeExitPoint exitPoint in exitPoints)
        {
            if (exitPoint != null)
                exitIDs.Add(exitPoint.Exit);
        }

        if (exitIDs.Count == 0)
        {
            Debug.LogError("MazeExitRandomizer: No valid exit IDs found.");
            return;
        }

        // Pick one logical exit.
        int[] ids = new int[exitIDs.Count];
        exitIDs.CopyTo(ids);

        int randomIndex = Random.Range(0, ids.Length);
        CurrentExitID = ids[randomIndex];

        // Keep this for compatibility.
        CurrentExitIndex = randomIndex;

        // Close everything first.
        foreach (MazeExitPoint exitPoint in exitPoints)
        {
            if (exitPoint != null)
                exitPoint.Close();
        }

        // Open every physical exit belonging to the selected logical exit.
        foreach (MazeExitPoint exitPoint in exitPoints)
        {
            if (exitPoint != null && exitPoint.Exit == CurrentExitID)
            {
                exitPoint.Open();
            }
        }
    }
}